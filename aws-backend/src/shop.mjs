import { DynamoDBClient } from "@aws-sdk/client-dynamodb";
import {
  DynamoDBDocumentClient,
  GetCommand,
  UpdateCommand,
} from "@aws-sdk/lib-dynamodb";
import { normalizeProfile } from "./profile.mjs";

const ddb = DynamoDBDocumentClient.from(new DynamoDBClient({}));
const USERS_TABLE = process.env.USERS_TABLE;

const MAX_WEAPON_LEVEL = 10;

export const CHARACTER_CATALOG = [
  {
    index: 0,
    id: "standard",
    name: "Tiêu Chuẩn",
    perk: "Cân bằng mọi chỉ số",
    price: 0,
  },
  {
    index: 1,
    id: "marksman",
    name: "Xạ Thủ",
    perk: "+15% Tốc độ bắn",
    price: 300,
  },
  {
    index: 2,
    id: "armored",
    name: "Thiết Giáp",
    perk: "+25% Phòng thủ",
    price: 400,
  },
  {
    index: 3,
    id: "specops",
    name: "Đặc Nhiệm",
    perk: "+10% Tất cả chỉ số",
    price: 500,
  },
  {
    index: 4,
    id: "medic",
    name: "Quân Y",
    perk: "Hồi 1% Máu mỗi giây",
    price: 600,
  },
  {
    index: 5,
    id: "mobility",
    name: "Cơ Động",
    perk: "+15% Tốc độ chạy",
    price: 800,
  },
  {
    index: 6,
    id: "recon",
    name: "Trinh Sát",
    perk: "+20% EXP nhận được",
    price: 900,
  },
  {
    index: 7,
    id: "juggernaut",
    name: "Cảm Tử",
    perk: "+20% Máu tối đa",
    price: 1200,
  },
  {
    index: 8,
    id: "firepower",
    name: "Hỏa Lực",
    perk: "+15% Sát thương",
    price: 1500,
  },
];

export const WEAPON_CATALOG = [
  {
    id: "pistol",
    name: "Súng Lục (Pistol)",
    description: "+12% Sát thương, +4% Tốc bắn, +10% Đạn / cấp",
    baseUpgradeCost: 150,
    maxLevel: MAX_WEAPON_LEVEL,
  },
  {
    id: "rifle",
    name: "Súng Trường (Rifle)",
    description: "+12% Sát thương, +4% Tốc bắn, +10% Đạn / cấp",
    baseUpgradeCost: 200,
    maxLevel: MAX_WEAPON_LEVEL,
  },
  {
    id: "shotgun",
    name: "Shotgun",
    description: "+12% Sát thương, +4% Tốc bắn, +10% Đạn / cấp",
    baseUpgradeCost: 250,
    maxLevel: MAX_WEAPON_LEVEL,
  },
];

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

const handleGetCatalog = async () => {
  return json(200, {
    characters: CHARACTER_CATALOG,
    weapons: WEAPON_CATALOG,
  });
};

const handleBuyCharacter = async (userId, body) => {
  const characterIndex = Number(body.characterIndex);
  const character = CHARACTER_CATALOG.find((c) => c.index === characterIndex);
  if (!character) {
    return json(400, { error: "Chuyên môn không hợp lệ!" });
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

  const profile = normalizeProfile(userRes.Item);
  if (profile.unlockedCharacters.includes(characterIndex)) {
    return json(400, { error: "Bạn đã sở hữu chuyên môn này rồi!" });
  }

  if (profile.gold < character.price) {
    return json(400, {
      error: `Không đủ Vàng! Cần ${character.price} Vàng.`,
    });
  }

  const newUnlocked = Array.from(new Set([...profile.unlockedCharacters, characterIndex])).sort((a, b) => a - b);

  try {
    const res = await ddb.send(
      new UpdateCommand({
        TableName: USERS_TABLE,
        Key: { userId },
        UpdateExpression:
          "SET gold = gold - :price, unlockedCharacters = :unlocked, selectedCharacterIndex = :idx, updatedAt = :now",
        ConditionExpression: "attribute_exists(userId) AND gold >= :price",
        ExpressionAttributeValues: {
          ":price": character.price,
          ":unlocked": newUnlocked,
          ":idx": characterIndex,
          ":now": new Date().toISOString(),
        },
        ReturnValues: "ALL_NEW",
      })
    );

    return json(200, { profile: normalizeProfile(res.Attributes) });
  } catch (err) {
    if (err?.name === "ConditionalCheckFailedException") {
      return json(400, { error: "Không đủ Vàng để mở khóa chuyên môn!" });
    }
    throw err;
  }
};

const handleSelectCharacter = async (userId, body) => {
  const characterIndex = Number(body.characterIndex);
  const character = CHARACTER_CATALOG.find((c) => c.index === characterIndex);
  if (!character) {
    return json(400, { error: "Chuyên môn không hợp lệ!" });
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

  const profile = normalizeProfile(userRes.Item);
  if (characterIndex !== 0 && !profile.unlockedCharacters.includes(characterIndex)) {
    return json(403, { error: "Bạn chưa mở khóa chuyên môn này!" });
  }

  const res = await ddb.send(
    new UpdateCommand({
      TableName: USERS_TABLE,
      Key: { userId },
      UpdateExpression: "SET selectedCharacterIndex = :idx, updatedAt = :now",
      ConditionExpression: "attribute_exists(userId)",
      ExpressionAttributeValues: {
        ":idx": characterIndex,
        ":now": new Date().toISOString(),
      },
      ReturnValues: "ALL_NEW",
    })
  );

  return json(200, { profile: normalizeProfile(res.Attributes) });
};

const handleUpgradeWeapon = async (userId, body) => {
  const weaponId = String(body.weaponId || "").trim().toLowerCase();
  const weapon = WEAPON_CATALOG.find((w) => w.id === weaponId);
  if (!weapon) {
    return json(400, { error: "Vũ khí không hợp lệ!" });
  }

  const levelField = `${weaponId}Level`;

  const userRes = await ddb.send(
    new GetCommand({
      TableName: USERS_TABLE,
      Key: { userId },
    })
  );
  if (!userRes.Item) {
    return json(404, { error: "Không tìm thấy hồ sơ người chơi!" });
  }

  const profile = normalizeProfile(userRes.Item);
  const currentLevel = Number(profile[levelField] ?? 1);
  if (currentLevel >= weapon.maxLevel) {
    return json(400, { error: "Vũ khí đã đạt cấp tối đa!" });
  }

  const upgradeCost = weapon.baseUpgradeCost * currentLevel;
  if (profile.gold < upgradeCost) {
    return json(400, {
      error: `Không đủ Vàng! Cần ${upgradeCost} Vàng.`,
    });
  }

  try {
    const res = await ddb.send(
      new UpdateCommand({
        TableName: USERS_TABLE,
        Key: { userId },
        UpdateExpression: `SET gold = gold - :cost, ${levelField} = :nextLvl, updatedAt = :now`,
        ConditionExpression: "attribute_exists(userId) AND gold >= :cost",
        ExpressionAttributeValues: {
          ":cost": upgradeCost,
          ":nextLvl": currentLevel + 1,
          ":now": new Date().toISOString(),
        },
        ReturnValues: "ALL_NEW",
      })
    );

    return json(200, { profile: normalizeProfile(res.Attributes) });
  } catch (err) {
    if (err?.name === "ConditionalCheckFailedException") {
      return json(400, { error: "Không đủ Vàng để nâng cấp vũ khí!" });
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
    if (routeKey === "GET /shop/catalog") {
      return await handleGetCatalog();
    }
    if (routeKey === "POST /shop/buy-character") {
      return await handleBuyCharacter(userId, body);
    }
    if (routeKey === "POST /shop/select-character") {
      return await handleSelectCharacter(userId, body);
    }
    if (routeKey === "POST /shop/upgrade-weapon") {
      return await handleUpgradeWeapon(userId, body);
    }
    return json(404, { error: "Tính năng hiện không khả dụng!" });
  } catch (err) {
    console.error("Shop error:", err);
    return json(500, { error: "Không thể giao dịch lúc này, vui lòng thử lại!" });
  }
};
