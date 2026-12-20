import { DynamoDBClient } from "@aws-sdk/client-dynamodb";
import {
  DynamoDBDocumentClient,
  GetCommand,
  PutCommand,
  UpdateCommand,
} from "@aws-sdk/lib-dynamodb";
import { normalizeProfile } from "./profile.mjs";

const ddb = DynamoDBDocumentClient.from(new DynamoDBClient({}));

const QUESTS_TABLE = process.env.QUESTS_TABLE;
const USERS_TABLE = process.env.USERS_TABLE;

const CHECKIN_REWARDS = [100, 150, 200, 300, 400, 500, 1000];

const DAILY_QUESTS = [
  {
    id: "kill_30",
    title: "Tiêu diệt 30 Zombie",
    progressField: "killsToday",
    target: 30,
    rewardGold: 200,
  },
  {
    id: "win_1",
    title: "Hoàn thành 1 màn chơi",
    progressField: "winsToday",
    target: 1,
    rewardGold: 300,
  },
  {
    id: "upgrade_1",
    title: "Nâng cấp chỉ số / vũ khí",
    progressField: "upgradesToday",
    target: 1,
    rewardGold: 150,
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

export const getVietnamDateKey = (date = new Date()) => {
  const vnDate = new Date(date.getTime() + 7 * 60 * 60 * 1000);
  const y = vnDate.getUTCFullYear();
  const m = String(vnDate.getUTCMonth() + 1).padStart(2, "0");
  const d = String(vnDate.getUTCDate()).padStart(2, "0");
  return `${y}-${m}-${d}`;
};

const loadOrResetQuestRecord = async (userId) => {
  const today = getVietnamDateKey();
  const res = await ddb.send(
    new GetCommand({
      TableName: QUESTS_TABLE,
      Key: { userId },
    })
  );

  const existing = res.Item || {
    userId,
    checkInStreak: 0,
    lastCheckInDate: "",
    dailyDate: today,
    killsToday: 0,
    winsToday: 0,
    upgradesToday: 0,
    claimedQuestIds: [],
  };

  if (existing.dailyDate !== today) {
    return {
      ...existing,
      dailyDate: today,
      killsToday: 0,
      winsToday: 0,
      upgradesToday: 0,
      claimedQuestIds: [],
    };
  }

  return {
    ...existing,
    checkInStreak: Number(existing.checkInStreak ?? 0),
    lastCheckInDate: existing.lastCheckInDate || "",
    killsToday: Number(existing.killsToday ?? 0),
    winsToday: Number(existing.winsToday ?? 0),
    upgradesToday: Number(existing.upgradesToday ?? 0),
    claimedQuestIds: Array.isArray(existing.claimedQuestIds) ? existing.claimedQuestIds : [],
  };
};

const buildQuestsState = (record) => {
  const today = getVietnamDateKey();
  const checkedInToday = record.lastCheckInDate === today;
  const streak = Number(record.checkInStreak ?? 0);
  const nextCheckInDay = checkedInToday ? streak : streak >= 7 ? 1 : streak + 1;

  const quests = DAILY_QUESTS.map((q) => {
    const progress = Number(record[q.progressField] ?? 0);
    const claimed = record.claimedQuestIds.includes(q.id);
    const canClaim = !claimed && progress >= q.target;
    return {
      id: q.id,
      title: q.title,
      progress: Math.min(progress, q.target),
      target: q.target,
      rewardGold: q.rewardGold,
      claimed,
      canClaim,
    };
  });

  const hasClaimableReward = !checkedInToday || quests.some((q) => q.canClaim);

  return {
    dailyDate: today,
    checkInStreak: streak,
    checkedInToday,
    nextCheckInDay,
    checkInRewards: CHECKIN_REWARDS,
    hasClaimableReward,
    quests,
  };
};

const addGoldToUser = async (userId, amount) => {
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
  return normalizeProfile(res.Attributes);
};

const handleGetQuests = async (userId) => {
  const record = await loadOrResetQuestRecord(userId);
  return json(200, buildQuestsState(record));
};

const handleCheckIn = async (userId) => {
  const today = getVietnamDateKey();
  const record = await loadOrResetQuestRecord(userId);

  if (record.lastCheckInDate === today) {
    return json(400, { error: "Hôm nay bạn đã điểm danh rồi!" });
  }

  const nextDay = record.checkInStreak >= 7 ? 1 : record.checkInStreak + 1;
  const rewardGold = CHECKIN_REWARDS[nextDay - 1] ?? 100;

  const updatedRecord = {
    ...record,
    checkInStreak: nextDay,
    lastCheckInDate: today,
    updatedAt: new Date().toISOString(),
  };

  await ddb.send(
    new PutCommand({
      TableName: QUESTS_TABLE,
      Item: updatedRecord,
    })
  );

  const profile = await addGoldToUser(userId, rewardGold);
  return json(200, {
    profile,
    questsState: buildQuestsState(updatedRecord),
    rewardGold,
  });
};

const handleProgress = async (userId, body) => {
  const killsDelta = Math.max(0, Math.min(1000, Math.floor(Number(body.killsDelta ?? 0))));
  const winsDelta = Math.max(0, Math.min(10, Math.floor(Number(body.winsDelta ?? 0))));
  const upgradesDelta = Math.max(0, Math.min(20, Math.floor(Number(body.upgradesDelta ?? 0))));

  const record = await loadOrResetQuestRecord(userId);
  const updatedRecord = {
    ...record,
    killsToday: record.killsToday + killsDelta,
    winsToday: record.winsToday + winsDelta,
    upgradesToday: record.upgradesToday + upgradesDelta,
    updatedAt: new Date().toISOString(),
  };

  await ddb.send(
    new PutCommand({
      TableName: QUESTS_TABLE,
      Item: updatedRecord,
    })
  );

  return json(200, {
    questsState: buildQuestsState(updatedRecord),
  });
};

const handleClaim = async (userId, body) => {
  const questId = String(body.questId || "").trim();
  const questDef = DAILY_QUESTS.find((q) => q.id === questId);
  if (!questDef) {
    return json(400, { error: "Nhiệm vụ không hợp lệ!" });
  }

  const record = await loadOrResetQuestRecord(userId);
  if (record.claimedQuestIds.includes(questId)) {
    return json(400, { error: "Bạn đã nhận thưởng nhiệm vụ này rồi!" });
  }

  const progress = Number(record[questDef.progressField] ?? 0);
  if (progress < questDef.target) {
    return json(400, { error: "Chưa hoàn thành mục tiêu nhiệm vụ!" });
  }

  const updatedRecord = {
    ...record,
    claimedQuestIds: [...record.claimedQuestIds, questId],
    updatedAt: new Date().toISOString(),
  };

  await ddb.send(
    new PutCommand({
      TableName: QUESTS_TABLE,
      Item: updatedRecord,
    })
  );

  const profile = await addGoldToUser(userId, questDef.rewardGold);
  return json(200, {
    profile,
    questsState: buildQuestsState(updatedRecord),
    rewardGold: questDef.rewardGold,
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
    if (routeKey === "GET /quests") {
      return await handleGetQuests(userId);
    }
    if (routeKey === "POST /quests/checkin") {
      return await handleCheckIn(userId);
    }
    if (routeKey === "POST /quests/progress") {
      return await handleProgress(userId, body);
    }
    if (routeKey === "POST /quests/claim") {
      return await handleClaim(userId, body);
    }
    return json(404, { error: "Tính năng hiện không khả dụng!" });
  } catch (err) {
    console.error("Quests error:", err);
    return json(500, { error: "Không thể tải nhiệm vụ lúc này, vui lòng thử lại!" });
  }
};
