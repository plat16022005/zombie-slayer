import { DynamoDBClient } from "@aws-sdk/client-dynamodb";
import {
  DynamoDBDocumentClient,
  GetCommand,
  TransactWriteCommand,
  UpdateCommand,
} from "@aws-sdk/lib-dynamodb";

const ddb = DynamoDBDocumentClient.from(new DynamoDBClient({}));

const USERS_TABLE = process.env.USERS_TABLE;
const USERNAMES_TABLE = process.env.USERNAMES_TABLE;

const ATTACK_PER_POINT = Number(process.env.ATTACK_PER_POINT || 5);
const HP_PER_POINT = Number(process.env.HP_PER_POINT || 20);
const DEFEND_PER_POINT = Number(process.env.DEFEND_PER_POINT || 2);
const GOLD_PER_POINT = Number(process.env.GOLD_PER_POINT || 20);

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

export const normalizeProfile = (item) => {
  if (!item) return null;
  const unlocked = Array.isArray(item.unlockedCharacters)
    ? Array.from(new Set([0, ...item.unlockedCharacters.map((n) => Number(n)).filter((n) => Number.isInteger(n) && n >= 0 && n <= 8)]))
    : [0];
  unlocked.sort((a, b) => a - b);

  const selected = Number.isInteger(Number(item.selectedCharacterIndex))
    ? Number(item.selectedCharacterIndex)
    : 0;

  return {
    ...item,
    attack: Number(item.attack ?? 20),
    maxHp: Number(item.maxHp ?? 100),
    speed: Number(item.speed ?? 10),
    defend: Number(item.defend ?? 5),
    gold: Number(item.gold ?? 0),
    currentLevel: Number(item.currentLevel ?? 1),
    selectedCharacterIndex: unlocked.includes(selected) ? selected : 0,
    unlockedCharacters: unlocked,
    pistolLevel: Math.max(1, Number(item.pistolLevel ?? 1)),
    rifleLevel: Math.max(1, Number(item.rifleLevel ?? 1)),
    shotgunLevel: Math.max(1, Number(item.shotgunLevel ?? 1)),
  };
};

const handleGetProfile = async (userId) => {
  const res = await ddb.send(
    new GetCommand({
      TableName: USERS_TABLE,
      Key: { userId },
    })
  );

  if (!res.Item) {
    return json(200, { exists: false });
  }

  return json(200, {
    exists: true,
    profile: normalizeProfile(res.Item),
  });
};

const handleCreateProfile = async (userId, body) => {
  const username = (body.username || "").trim();
  if (!/^[A-Za-z0-9]{3,15}$/.test(username)) {
    return json(400, {
      error: "Tên nhân vật phải dài 3-15 ký tự, chỉ gồm chữ cái và số!",
    });
  }

  const usernameLower = username.toLowerCase();
  const now = new Date().toISOString();

  const newProfile = {
    userId,
    username,
    attack: 20,
    maxHp: 100,
    speed: 10,
    defend: 5,
    gold: 0,
    currentLevel: 1,
    selectedCharacterIndex: 0,
    unlockedCharacters: [0],
    pistolLevel: 1,
    rifleLevel: 1,
    shotgunLevel: 1,
    createdAt: now,
    updatedAt: now,
  };

  try {
    await ddb.send(
      new TransactWriteCommand({
        TransactItems: [
          {
            Put: {
              TableName: USERS_TABLE,
              Item: newProfile,
              ConditionExpression: "attribute_not_exists(userId)",
            },
          },
          {
            Put: {
              TableName: USERNAMES_TABLE,
              Item: {
                usernameLower,
                username,
                userId,
              },
              ConditionExpression: "attribute_not_exists(usernameLower)",
            },
          },
        ],
      })
    );

    return json(200, { profile: normalizeProfile(newProfile) });
  } catch (err) {
    if (err?.name === "TransactionCanceledException") {
      const usernameCheck = await ddb.send(
        new GetCommand({
          TableName: USERNAMES_TABLE,
          Key: { usernameLower },
        })
      );
      if (usernameCheck.Item) {
        return json(409, { error: "Tên đã tồn tại, vui lòng chọn tên khác!" });
      }
      const existingProfile = await ddb.send(
        new GetCommand({
          TableName: USERS_TABLE,
          Key: { userId },
        })
      );
      if (existingProfile.Item) {
        return json(200, { profile: normalizeProfile(existingProfile.Item) });
      }
      return json(409, { error: "Không thể tạo nhân vật, vui lòng thử lại!" });
    }
    throw err;
  }
};

const handleUpgradeProfile = async (userId, body) => {
  const attackPoints = body.attackPoints ?? 0;
  const hpPoints = body.hpPoints ?? 0;
  const defendPoints = body.defendPoints ?? 0;

  if (
    !Number.isInteger(attackPoints) ||
    !Number.isInteger(hpPoints) ||
    !Number.isInteger(defendPoints) ||
    attackPoints < 0 ||
    hpPoints < 0 ||
    defendPoints < 0
  ) {
    return json(400, { error: "Số điểm nâng cấp không hợp lệ!" });
  }

  const totalPoints = attackPoints + hpPoints + defendPoints;
  if (totalPoints <= 0) {
    return json(400, { error: "Bạn chưa cộng điểm nào!" });
  }

  const totalCost = totalPoints * GOLD_PER_POINT;
  const atkDelta = attackPoints * ATTACK_PER_POINT;
  const hpDelta = hpPoints * HP_PER_POINT;
  const defDelta = defendPoints * DEFEND_PER_POINT;

  try {
    const res = await ddb.send(
      new UpdateCommand({
        TableName: USERS_TABLE,
        Key: { userId },
        UpdateExpression:
          "SET attack = attack + :atk, maxHp = maxHp + :hp, defend = defend + :def, gold = gold - :cost, updatedAt = :now",
        ConditionExpression: "attribute_exists(userId) AND gold >= :cost",
        ExpressionAttributeValues: {
          ":atk": atkDelta,
          ":hp": hpDelta,
          ":def": defDelta,
          ":cost": totalCost,
          ":now": new Date().toISOString(),
        },
        ReturnValues: "ALL_NEW",
      })
    );

    return json(200, { profile: normalizeProfile(res.Attributes) });
  } catch (err) {
    if (err?.name === "ConditionalCheckFailedException") {
      return json(400, { error: "Không đủ Vàng để nâng cấp!" });
    }
    throw err;
  }
};

const handleAddGold = async (userId, body) => {
  const amount = body.amount;
  if (!Number.isInteger(amount) || amount <= 0) {
    return json(400, { error: "Số vàng cộng thêm không hợp lệ!" });
  }

  try {
    const res = await ddb.send(
      new UpdateCommand({
        TableName: USERS_TABLE,
        Key: { userId },
        UpdateExpression: "SET gold = gold + :amt, updatedAt = :now",
        ConditionExpression: "attribute_exists(userId)",
        ExpressionAttributeValues: {
          ":amt": amount,
          ":now": new Date().toISOString(),
        },
        ReturnValues: "ALL_NEW",
      })
    );

    return json(200, { profile: normalizeProfile(res.Attributes) });
  } catch (err) {
    if (err?.name === "ConditionalCheckFailedException") {
      return json(404, { error: "Không tìm thấy hồ sơ người chơi!" });
    }
    throw err;
  }
};

const handleUnlockLevel = async (userId, body) => {
  const newLevel = body.currentLevel;
  if (!Number.isInteger(newLevel) || newLevel < 1) {
    return json(400, { error: "Cấp độ màn chơi không hợp lệ!" });
  }

  try {
    const res = await ddb.send(
      new UpdateCommand({
        TableName: USERS_TABLE,
        Key: { userId },
        UpdateExpression: "SET currentLevel = :lvl, updatedAt = :now",
        ConditionExpression: "attribute_exists(userId) AND currentLevel < :lvl",
        ExpressionAttributeValues: {
          ":lvl": newLevel,
          ":now": new Date().toISOString(),
        },
        ReturnValues: "ALL_NEW",
      })
    );

    return json(200, { profile: normalizeProfile(res.Attributes) });
  } catch (err) {
    if (err?.name === "ConditionalCheckFailedException") {
      const current = await ddb.send(
        new GetCommand({
          TableName: USERS_TABLE,
          Key: { userId },
        })
      );
      if (current.Item) {
        return json(200, { profile: normalizeProfile(current.Item) });
      }
      return json(404, { error: "Không tìm thấy hồ sơ người chơi!" });
    }
    throw err;
  }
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
    if (routeKey === "GET /profile") {
      return await handleGetProfile(userId);
    }
    if (routeKey === "POST /profile") {
      return await handleCreateProfile(userId, body);
    }
    if (routeKey === "POST /profile/upgrade") {
      return await handleUpgradeProfile(userId, body);
    }
    if (routeKey === "POST /profile/gold" || routeKey === "PATCH /profile/level") {
      return json(403, { error: "Tính năng cộng vàng/mở khóa màn trực tiếp đã bị vô hiệu hóa để bảo mật!" });
    }
    return json(404, { error: "Tính năng hiện không khả dụng!" });
  } catch (err) {
    console.error("Profile error:", err);
    return json(500, { error: "Không thể lưu dữ liệu lúc này, vui lòng thử lại!" });
  }
};
