import { DynamoDBClient } from "@aws-sdk/client-dynamodb";
import {
  DynamoDBDocumentClient,
  GetCommand,
  PutCommand,
  QueryCommand,
} from "@aws-sdk/lib-dynamodb";

const ddb = DynamoDBDocumentClient.from(new DynamoDBClient({}));

const LEADERBOARD_TABLE = process.env.LEADERBOARD_TABLE;
const USERS_TABLE = process.env.USERS_TABLE;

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

export const getVietnamWeekKey = (date = new Date()) => {
  const vnDate = new Date(date.getTime() + 7 * 60 * 60 * 1000);
  const target = new Date(Date.UTC(vnDate.getUTCFullYear(), vnDate.getUTCMonth(), vnDate.getUTCDate()));
  const dayNum = target.getUTCDay() || 7;
  target.setUTCDate(target.getUTCDate() + 4 - dayNum);
  const yearStart = new Date(Date.UTC(target.getUTCFullYear(), 0, 1));
  const weekNo = Math.ceil(((target - yearStart) / 86400000 + 1) / 7);
  return `WEEK_${target.getUTCFullYear()}_${String(weekNo).padStart(2, "0")}`;
};

const formatEntry = (item, rank = 0, useWeekly = false) => {
  if (!item) return null;
  return {
    rank,
    userId: item.userId,
    username: item.username || "Soldier",
    score: useWeekly ? Number(item.weeklyScore ?? 0) : Number(item.score ?? 0),
    zombiesKilled: Number(item.zombiesKilled ?? 0),
    survivalSeconds: Number(item.survivalSeconds ?? 0),
    level: Number(item.level ?? 1),
    isWin: Boolean(item.isWin),
    updatedAt: item.updatedAt || "",
  };
};

const handleSubmit = async (userId, body) => {
  const score = Math.max(0, Math.floor(Number(body.score ?? 0)));
  const zombiesKilled = Math.max(0, Math.floor(Number(body.zombiesKilled ?? 0)));
  const survivalSeconds = Math.max(0, Math.floor(Number(body.survivalSeconds ?? 0)));
  const level = Math.max(1, Math.floor(Number(body.level ?? 1)));
  const isWin = Boolean(body.isWin);

  if (!Number.isFinite(score) || score > 10000000) {
    return json(400, { error: "Điểm số không hợp lệ!" });
  }

  const userRes = await ddb.send(
    new GetCommand({
      TableName: USERS_TABLE,
      Key: { userId },
    })
  );
  const username = userRes.Item?.username || "Soldier";

  const existingRes = await ddb.send(
    new GetCommand({
      TableName: LEADERBOARD_TABLE,
      Key: { userId },
    })
  );
  const existing = existingRes.Item;
  const currentWeek = getVietnamWeekKey();
  const now = new Date().toISOString();

  const prevGlobalScore = existing ? Number(existing.score ?? 0) : 0;
  const isNewBest = !existing || score > prevGlobalScore;

  const sameWeek = existing && existing.weeklyKey === currentWeek;
  const prevWeeklyScore = sameWeek ? Number(existing.weeklyScore ?? 0) : 0;
  const newWeeklyScore = Math.max(prevWeeklyScore, score);

  const item = {
    userId,
    username,
    boardKey: "GLOBAL",
    score: isNewBest ? score : prevGlobalScore,
    weeklyKey: currentWeek,
    weeklyScore: newWeeklyScore,
    zombiesKilled: isNewBest ? zombiesKilled : Math.max(Number(existing?.zombiesKilled ?? 0), zombiesKilled),
    survivalSeconds: isNewBest ? survivalSeconds : Math.max(Number(existing?.survivalSeconds ?? 0), survivalSeconds),
    level: isNewBest ? level : Math.max(Number(existing?.level ?? 1), level),
    isWin: isNewBest ? isWin : Boolean(existing?.isWin) || isWin,
    updatedAt: now,
  };

  await ddb.send(
    new PutCommand({
      TableName: LEADERBOARD_TABLE,
      Item: item,
    })
  );

  return json(200, {
    myEntry: formatEntry(item, 0, false),
    isNewBest,
  });
};

const handleGetLeaderboard = async (userId) => {
  const currentWeek = getVietnamWeekKey();

  const [globalRes, weeklyRes, myRes] = await Promise.all([
    ddb.send(
      new QueryCommand({
        TableName: LEADERBOARD_TABLE,
        IndexName: "GlobalScoreIndex",
        KeyConditionExpression: "boardKey = :bk",
        ExpressionAttributeValues: {
          ":bk": "GLOBAL",
        },
        ScanIndexForward: false,
        Limit: 20,
      })
    ),
    ddb.send(
      new QueryCommand({
        TableName: LEADERBOARD_TABLE,
        IndexName: "WeeklyScoreIndex",
        KeyConditionExpression: "weeklyKey = :wk",
        ExpressionAttributeValues: {
          ":wk": currentWeek,
        },
        ScanIndexForward: false,
        Limit: 20,
      })
    ),
    ddb.send(
      new GetCommand({
        TableName: LEADERBOARD_TABLE,
        Key: { userId },
      })
    ),
  ]);

  const topPlayers = (globalRes.Items || []).map((item, idx) => formatEntry(item, idx + 1, false));
  const weeklyTopPlayers = (weeklyRes.Items || []).map((item, idx) => formatEntry(item, idx + 1, true));

  let myRank = 0;
  let myEntry = null;
  if (myRes.Item) {
    const found = topPlayers.find((e) => e.userId === userId);
    if (found) {
      myRank = found.rank;
    } else {
      const higherRes = await ddb.send(
        new QueryCommand({
          TableName: LEADERBOARD_TABLE,
          IndexName: "GlobalScoreIndex",
          KeyConditionExpression: "boardKey = :bk AND score > :myScore",
          ExpressionAttributeValues: {
            ":bk": "GLOBAL",
            ":myScore": Number(myRes.Item.score ?? 0),
          },
          Select: "COUNT",
        })
      );
      myRank = (higherRes.Count || 0) + 1;
    }
    myEntry = formatEntry(myRes.Item, myRank, false);
  }

  return json(200, {
    topPlayers,
    weeklyTopPlayers,
    myEntry,
    myRank,
    weeklyKey: currentWeek,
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
    if (routeKey === "POST /leaderboard/submit") {
      return await handleSubmit(userId, body);
    }
    if (routeKey === "GET /leaderboard") {
      return await handleGetLeaderboard(userId);
    }
    return json(404, { error: "Tính năng hiện không khả dụng!" });
  } catch (err) {
    console.error("Leaderboard error:", err);
    return json(500, { error: "Không thể tải bảng xếp hạng lúc này, vui lòng thử lại!" });
  }
};
