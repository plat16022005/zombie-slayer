import { DynamoDBClient } from "@aws-sdk/client-dynamodb";
import {
  DynamoDBDocumentClient,
  QueryCommand,
  UpdateCommand,
} from "@aws-sdk/lib-dynamodb";
import { getVietnamWeekKey } from "./leaderboard.mjs";

const ddb = DynamoDBDocumentClient.from(new DynamoDBClient({}));
const LEADERBOARD_TABLE = process.env.LEADERBOARD_TABLE;
const USERS_TABLE = process.env.USERS_TABLE;

const WEEKLY_PRIZES = [2000, 1200, 700];

const handleDailyReset = async () => {
  console.log("[Scheduler] Daily quest reset cycle triggered at", new Date().toISOString());
  return { ok: true, task: "daily_reset" };
};

const handleWeeklyReward = async () => {
  // Runs at UTC+7 Monday 00:00 — reward the week that just ended (2 hours ago)
  const prevWeekDate = new Date(Date.now() - 2 * 60 * 60 * 1000);
  const prevWeekKey = getVietnamWeekKey(prevWeekDate);

  console.log("[Scheduler] Distributing weekly rewards for", prevWeekKey);

  const res = await ddb.send(
    new QueryCommand({
      TableName: LEADERBOARD_TABLE,
      IndexName: "WeeklyScoreIndex",
      KeyConditionExpression: "weeklyKey = :wk",
      ExpressionAttributeValues: {
        ":wk": prevWeekKey,
      },
      ScanIndexForward: false,
      Limit: 3,
    })
  );

  const winners = res.Items || [];
  let rewarded = 0;

  for (let i = 0; i < winners.length && i < WEEKLY_PRIZES.length; i++) {
    const entry = winners[i];
    const prize = WEEKLY_PRIZES[i];
    if (!entry.userId || Number(entry.weeklyScore ?? 0) <= 0) continue;

    try {
      await ddb.send(
        new UpdateCommand({
          TableName: USERS_TABLE,
          Key: { userId: entry.userId },
          UpdateExpression: "SET gold = gold + :prize, lastRewardedWeek = :wk, updatedAt = :now",
          ConditionExpression:
            "attribute_exists(userId) AND (attribute_not_exists(lastRewardedWeek) OR lastRewardedWeek <> :wk)",
          ExpressionAttributeValues: {
            ":prize": prize,
            ":wk": prevWeekKey,
            ":now": new Date().toISOString(),
          },
        })
      );
      rewarded++;
      console.log(`[Scheduler] Awarded ${prize}G to #${i + 1} ${entry.username} (${entry.userId})`);
    } catch (err) {
      if (err?.name === "ConditionalCheckFailedException") {
        console.log(`[Scheduler] Skipped already rewarded user ${entry.userId} for ${prevWeekKey}`);
      } else {
        console.error(`[Scheduler] Failed awarding ${entry.userId}:`, err);
      }
    }
  }

  return { ok: true, task: "weekly_reward", weekKey: prevWeekKey, rewarded };
};

export const handler = async (event) => {
  const task = event?.task || "";
  if (task === "daily_reset") {
    return await handleDailyReset();
  }
  if (task === "weekly_reward") {
    return await handleWeeklyReward();
  }
  console.log("[Scheduler] Unknown task event:", JSON.stringify(event));
  return { ok: false, task };
};
