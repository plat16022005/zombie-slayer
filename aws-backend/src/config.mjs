import { S3Client, GetObjectCommand } from "@aws-sdk/client-s3";

const s3 = new S3Client({});
const BUCKET = process.env.REMOTE_CONFIG_BUCKET;
const CONFIG_KEY = process.env.REMOTE_CONFIG_KEY || "game-config.json";

export const DEFAULT_GAME_CONFIG = {
  eventBannerText: "Chào mừng đến Zombie Slayer! Điểm danh 7 ngày & đua Top tuần nhận Vàng!",
  goldMultiplier: 1.0,
  upgradeGoldPerPoint: 20,
  attackPerPoint: 5,
  hpPerPoint: 20,
  defendPerPoint: 2,
  enemyHpMultiplier: 1.0,
  enemyDamageMultiplier: 1.0,
  pistol: {
    fireRate: 0.4,
    maxAmmo: 10,
    reloadTime: 1.0,
    damageMultiplier: 1.0,
  },
  rifle: {
    fireRate: 0.15,
    maxAmmo: 30,
    reloadTime: 2.0,
    damageMultiplier: 1.0,
  },
  shotgun: {
    fireRate: 1.2,
    maxAmmo: 20,
    reloadTime: 2.0,
    damageMultiplier: 1.0,
  },
};

const json = (statusCode, body) => ({
  statusCode,
  headers: {
    "Content-Type": "application/json",
    "Cache-Control": "public, max-age=60",
  },
  body: JSON.stringify(body),
});

export const handler = async () => {
  if (!BUCKET) {
    return json(200, DEFAULT_GAME_CONFIG);
  }

  try {
    const res = await s3.send(
      new GetObjectCommand({
        Bucket: BUCKET,
        Key: CONFIG_KEY,
      })
    );
    const text = await res.Body.transformToString("utf-8");
    const parsed = JSON.parse(text);
    return json(200, {
      ...DEFAULT_GAME_CONFIG,
      ...parsed,
      pistol: { ...DEFAULT_GAME_CONFIG.pistol, ...(parsed.pistol || {}) },
      rifle: { ...DEFAULT_GAME_CONFIG.rifle, ...(parsed.rifle || {}) },
      shotgun: { ...DEFAULT_GAME_CONFIG.shotgun, ...(parsed.shotgun || {}) },
    });
  } catch (err) {
    if (err?.name === "NoSuchKey" || err?.$metadata?.httpStatusCode === 404) {
      return json(200, DEFAULT_GAME_CONFIG);
    }
    console.warn("Remote config S3 fallback:", err?.message || err);
    return json(200, DEFAULT_GAME_CONFIG);
  }
};
