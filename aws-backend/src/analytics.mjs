import { randomUUID } from "node:crypto";
import { SQSClient, SendMessageCommand } from "@aws-sdk/client-sqs";
import { FirehoseClient, PutRecordBatchCommand } from "@aws-sdk/client-firehose";

const sqs = new SQSClient({});
const firehose = new FirehoseClient({});

const ANALYTICS_QUEUE_URL = process.env.ANALYTICS_QUEUE_URL;
const ANALYTICS_FIREHOSE_NAME = process.env.ANALYTICS_FIREHOSE_NAME;

const ALLOWED_EVENTS = new Set([
  "LevelStart",
  "LevelComplete",
  "DieAtWave",
  "CardSelected",
  "WeaponUsed",
]);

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

const getVietnamDate = (date = new Date()) => {
  const vn = new Date(date.getTime() + 7 * 60 * 60 * 1000);
  const y = vn.getUTCFullYear();
  const m = String(vn.getUTCMonth() + 1).padStart(2, "0");
  const d = String(vn.getUTCDate()).padStart(2, "0");
  return `${y}-${m}-${d}`;
};

const safeStr = (val, maxLen = 64) => String(val ?? "").trim().slice(0, maxLen);

const normalizeEvent = (raw, userId) => {
  const eventType = safeStr(raw.eventType || raw.event_type, 32);
  if (!ALLOWED_EVENTS.has(eventType)) return null;

  const now = new Date();
  return {
    event_id: randomUUID(),
    event_time: now.toISOString(),
    dt: getVietnamDate(now),
    user_id: userId,
    event_type: eventType,
    level: Math.max(0, Math.min(100, Math.floor(Number(raw.level ?? 0)))),
    wave: Math.max(0, Math.min(100, Math.floor(Number(raw.wave ?? 0)))),
    survival_seconds: Math.max(0, Math.min(7200, Math.floor(Number(raw.survivalSeconds ?? raw.survival_seconds ?? 0)))),
    zombies_killed: Math.max(0, Math.min(10000, Math.floor(Number(raw.zombiesKilled ?? raw.zombies_killed ?? 0)))),
    card_name: safeStr(raw.cardName ?? raw.card_name, 64),
    card_level: Math.max(0, Math.min(20, Math.floor(Number(raw.cardLevel ?? raw.card_level ?? 0)))),
    is_buff: Boolean(raw.isBuff ?? raw.is_buff ?? false),
    weapon_name: safeStr(raw.weaponName ?? raw.weapon_name, 32),
    is_win: Boolean(raw.isWin ?? raw.is_win ?? false),
    match_id: safeStr(raw.matchId ?? raw.match_id, 64),
    client_version: safeStr(raw.clientVersion ?? raw.client_version, 16),
  };
};

export const ingestHandler = async (event) => {
  const userId = getUserId(event);
  if (!userId) {
    return json(401, { error: "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại!" });
  }
  if (!ANALYTICS_QUEUE_URL) {
    return json(503, { error: "Hệ thống ghi nhận tạm thời chưa sẵn sàng!" });
  }

  const body = parseBody(event);
  if (body === null) {
    return json(400, { error: "Dữ liệu gửi lên không hợp lệ!" });
  }

  const list = Array.isArray(body.events) ? body.events.slice(0, 10) : [body];
  const validEvents = list.map((e) => normalizeEvent(e || {}, userId)).filter(Boolean);

  if (validEvents.length === 0) {
    return json(400, { error: "Không có sự kiện hợp lệ!" });
  }

  await Promise.all(
    validEvents.map((ev) =>
      sqs.send(
        new SendMessageCommand({
          QueueUrl: ANALYTICS_QUEUE_URL,
          MessageBody: JSON.stringify(ev),
        })
      )
    )
  );

  return json(200, { accepted: validEvents.length });
};

export const processHandler = async (event) => {
  const records = Array.isArray(event.Records) ? event.Records : [];
  if (records.length === 0 || !ANALYTICS_FIREHOSE_NAME) {
    return { batchItemFailures: [] };
  }

  const batchItemFailures = [];
  const validEntries = [];

  for (const rec of records) {
    try {
      const parsed = JSON.parse(rec.body);
      validEntries.push({
        messageId: rec.messageId,
        data: Buffer.from(`${JSON.stringify(parsed)}\n`, "utf8"),
      });
    } catch (err) {
      console.error("Skipping malformed analytics record:", rec.messageId, err);
    }
  }

  if (validEntries.length === 0) {
    return { batchItemFailures };
  }

  try {
    const res = await firehose.send(
      new PutRecordBatchCommand({
        DeliveryStreamName: ANALYTICS_FIREHOSE_NAME,
        Records: validEntries.map((e) => ({ Data: e.data })),
      })
    );

    if (res.FailedPutCount > 0 && Array.isArray(res.RequestResponses)) {
      res.RequestResponses.forEach((resp, idx) => {
        if (resp.ErrorCode) {
          console.error("Firehose record failed:", resp.ErrorCode, resp.ErrorMessage);
          batchItemFailures.push({ itemIdentifier: validEntries[idx].messageId });
        }
      });
    }
  } catch (err) {
    console.error("Firehose PutRecordBatch error:", err);
    for (const e of validEntries) {
      batchItemFailures.push({ itemIdentifier: e.messageId });
    }
  }

  return { batchItemFailures };
};
