import { randomUUID } from "node:crypto";
import { DynamoDBClient } from "@aws-sdk/client-dynamodb";
import {
  DynamoDBDocumentClient,
  GetCommand,
  PutCommand,
  UpdateCommand,
} from "@aws-sdk/lib-dynamodb";
import { S3Client, GetObjectCommand } from "@aws-sdk/client-s3";
import { normalizeProfile } from "./profile.mjs";

const ddb = DynamoDBDocumentClient.from(new DynamoDBClient({}));
const s3 = new S3Client({});

const MATCH_SESSIONS_TABLE = process.env.MATCH_SESSIONS_TABLE;
const USERS_TABLE = process.env.USERS_TABLE;
const REMOTE_CONFIG_BUCKET = process.env.REMOTE_CONFIG_BUCKET;
const REMOTE_CONFIG_KEY = process.env.REMOTE_CONFIG_KEY || "game-config.json";

const MIN_WIN_DURATION_SECONDS = {
  1: 160, // Level 1: SurviveTime (180s)
  2: 15,  // Level 2: KillAllZombies (4 waves)
  3: 20,  // Level 3: KillBoss (6 waves + Boss)
};

const json = (statusCode, body) => ({
  statusCode,
  headers: {
    "Content-Type": "application/json",
  },
  body: JSON.stringify(body),
});

const parseBody = (event) => {
  if (!event.body) return {};
  try {
    return JSON.parse(event.body);
  } catch {
    return null;
  }
};

const getUserId = (event) => {
  return event.requestContext?.authorizer?.jwt?.claims?.sub || "";
};

const loadGoldMultiplier = async () => {
  if (!REMOTE_CONFIG_BUCKET) return 1.0;
  try {
    const res = await s3.send(
      new GetObjectCommand({
        Bucket: REMOTE_CONFIG_BUCKET,
        Key: REMOTE_CONFIG_KEY,
      })
    );
    const text = await res.Body.transformToString("utf-8");
    const parsed = JSON.parse(text);
    const mult = Number(parsed?.goldMultiplier ?? 1.0);
    return Number.isFinite(mult) && mult > 0 ? mult : 1.0;
  } catch (err) {
    console.warn("Match goldMultiplier fallback to 1.0:", err?.message || err);
    return 1.0;
  }
};

const handleStartMatch = async (userId, body) => {
  const level = Number(body.level ?? 1);
  if (!Number.isInteger(level) || level < 1 || level > 3) {
    return json(400, { error: "Màn chơi không hợp lệ!" });
  }

  const userRes = await ddb.send(
    new GetCommand({
      TableName: USERS_TABLE,
      Key: { userId },
    })
  );
  if (!userRes.Item) {
    return json(404, { error: "Không tìm thấy hồ sơ người chơi!" });
  }

  const currentLevel = Number(userRes.Item.currentLevel ?? 1);
  if (level > currentLevel) {
    return json(403, { error: "Bạn chưa mở khóa màn chơi này!" });
  }

  const matchId = randomUUID();
  const startedAtMs = Date.now();
  const ttl = Math.floor(startedAtMs / 1000) + 3600; // TTL 1 hour

  await ddb.send(
    new PutCommand({
      TableName: MATCH_SESSIONS_TABLE,
      Item: {
        matchId,
        userId,
        level,
        status: "ACTIVE",
        startedAtMs,
        ttl,
      },
    })
  );

  return json(200, {
    matchId,
    level,
    startedAtMs,
    minDurationSeconds: MIN_WIN_DURATION_SECONDS[level] ?? 15,
  });
};

const handleFinishMatch = async (userId, body) => {
  const matchId = String(body.matchId || "").trim();
  const isWin = Boolean(body.isWin);
  const zombiesKilled = Math.max(0, Math.min(5000, Math.floor(Number(body.zombiesKilled ?? 0))));
  const survivalSeconds = Math.max(0, Math.min(7200, Math.floor(Number(body.survivalSeconds ?? 0))));

  if (!matchId) {
    return json(400, { error: "Thiếu mã phiên trận đấu!" });
  }

  const sessionRes = await ddb.send(
    new GetCommand({
      TableName: MATCH_SESSIONS_TABLE,
      Key: { matchId },
    })
  );
  const session = sessionRes.Item;
  if (!session || session.userId !== userId) {
    return json(404, { error: "Không tìm thấy phiên trận đấu hợp lệ!" });
  }

  const nowMs = Date.now();
  const elapsedSec = Math.max(0, Math.floor((nowMs - Number(session.startedAtMs || nowMs)) / 1000));
  const level = Number(session.level || 1);
  const minDuration = MIN_WIN_DURATION_SECONDS[level] ?? 15;

  try {
    await ddb.send(
      new UpdateCommand({
        TableName: MATCH_SESSIONS_TABLE,
        Key: { matchId },
        UpdateExpression:
          "SET #s = :finished, finishedAtMs = :nowMs, elapsedSeconds = :elapsed, isWin = :isWin, zombiesKilled = :kills, survivalSeconds = :surv",
        ConditionExpression: "#s = :active",
        ExpressionAttributeNames: { "#s": "status" },
        ExpressionAttributeValues: {
          ":active": "ACTIVE",
          ":finished": isWin && elapsedSec < minDuration ? "REJECTED" : "FINISHED",
          ":nowMs": nowMs,
          ":elapsed": elapsedSec,
          ":isWin": isWin,
          ":kills": zombiesKilled,
          ":surv": survivalSeconds,
        },
      })
    );
  } catch (err) {
    if (err?.name === "ConditionalCheckFailedException") {
      return json(409, { error: "Phiên trận đấu đã được ghi nhận trước đó!" });
    }
    throw err;
  }

  if (isWin && elapsedSec < minDuration) {
    console.warn("Anti-cheat rejected fast win:", { userId, matchId, level, elapsedSec, minDuration });
    return json(400, { error: "Thời gian hoàn thành trận đấu không hợp lệ!" });
  }

  let earnedGold = 0;
  let unlockedLevel = 0;

  const userRes = await ddb.send(
    new GetCommand({
      TableName: USERS_TABLE,
      Key: { userId },
    })
  );
  if (!userRes.Item) {
    return json(404, { error: "Không tìm thấy hồ sơ người chơi!" });
  }

  let profile = normalizeProfile(userRes.Item);
  unlockedLevel = profile.currentLevel;

  if (isWin && level === profile.currentLevel) {
    const goldMult = await loadGoldMultiplier();
    earnedGold = Math.max(1, Math.round(1000 * goldMult));
    const nextLevel = level + 1;

    try {
      const upd = await ddb.send(
        new UpdateCommand({
          TableName: USERS_TABLE,
          Key: { userId },
          UpdateExpression: "SET gold = gold + :gold, currentLevel = :nextLvl, updatedAt = :now",
          ConditionExpression: "attribute_exists(userId) AND currentLevel = :expectedLvl",
          ExpressionAttributeValues: {
            ":gold": earnedGold,
            ":nextLvl": nextLevel,
            ":expectedLvl": level,
            ":now": new Date().toISOString(),
          },
          ReturnValues: "ALL_NEW",
        })
      );
      profile = normalizeProfile(upd.Attributes);
      unlockedLevel = profile.currentLevel;
    } catch (err) {
      if (err?.name === "ConditionalCheckFailedException") {
        // Level was already unlocked concurrently; do not double-award gold
        earnedGold = 0;
      } else {
        throw err;
      }
    }
  }

  return json(200, {
    verified: true,
    earnedGold,
    unlockedLevel,
    elapsedSeconds: elapsedSec,
    profile,
  });
};

export const handler = async (event) => {
  const userId = getUserId(event);
  if (!userId) {
    return json(401, { error: "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại!" });
  }

  const routeKey = event.routeKey || `${event.requestContext?.http?.method} ${event.rawPath}`;
  const body = parseBody(event);
  if (body === null) {
    return json(400, { error: "Dữ liệu gửi lên không hợp lệ!" });
  }

  try {
    if (routeKey === "POST /match/start") {
      return await handleStartMatch(userId, body);
    }
    if (routeKey === "POST /match/finish") {
      return await handleFinishMatch(userId, body);
    }
    return json(404, { error: "Tính năng hiện không khả dụng!" });
  } catch (err) {
    console.error("Match error:", err);
    return json(500, { error: "Không thể xác nhận trận đấu lúc này, vui lòng thử lại!" });
  }
};
