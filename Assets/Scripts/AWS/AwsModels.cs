using System;

[Serializable]
public class AuthRequest
{
    public string email;
    public string password;
}

[Serializable]
public class RefreshRequest
{
    public string refreshToken;
}

[Serializable]
public class AuthResponse
{
    public string userId;
    public string email;
    public string idToken;
    public string accessToken;
    public string refreshToken;
    public int expiresIn;
    public string message;
}

[Serializable]
public class UserProfileDto
{
    public string userId;
    public string username;
    public float attack;
    public float maxHp;
    public float speed;
    public float defend;
    public int gold;
    public int currentLevel;
    public int selectedCharacterIndex;
    public int[] unlockedCharacters;
    public int pistolLevel;
    public int rifleLevel;
    public int shotgunLevel;
}

[Serializable]
public class ProfileGetResponse
{
    public bool exists;
    public UserProfileDto profile;
}

[Serializable]
public class CreateProfileRequest
{
    public string username;
}

[Serializable]
public class ProfileResponse
{
    public UserProfileDto profile;
}

[Serializable]
public class UpgradeRequest
{
    public int attackPoints;
    public int hpPoints;
    public int defendPoints;
}

[Serializable]
public class AddGoldRequest
{
    public int amount;
}

[Serializable]
public class UnlockLevelRequest
{
    public int currentLevel;
}

[Serializable]
public class ApiErrorResponse
{
    public string error;
    public string message;
}

// ──── Leaderboard DTOs ────

[Serializable]
public class LeaderboardSubmitRequest
{
    public int score;
    public int zombiesKilled;
    public int survivalSeconds;
    public int level;
    public bool isWin;
}

[Serializable]
public class LeaderboardEntryDto
{
    public int rank;
    public string userId;
    public string username;
    public int score;
    public int zombiesKilled;
    public int survivalSeconds;
    public int level;
    public bool isWin;
    public string updatedAt;
}

[Serializable]
public class LeaderboardSubmitResponse
{
    public LeaderboardEntryDto myEntry;
    public bool isNewBest;
}

[Serializable]
public class LeaderboardResponse
{
    public LeaderboardEntryDto[] topPlayers;
    public LeaderboardEntryDto[] weeklyTopPlayers;
    public LeaderboardEntryDto myEntry;
    public int myRank;
    public string weeklyKey;
}

// ──── Shop DTOs ────

[Serializable]
public class CharacterCatalogItemDto
{
    public int index;
    public string id;
    public string name;
    public string perk;
    public int price;
}

[Serializable]
public class WeaponCatalogItemDto
{
    public string id;
    public string name;
    public string description;
    public int baseUpgradeCost;
    public int maxLevel;
}

[Serializable]
public class ShopCatalogResponse
{
    public CharacterCatalogItemDto[] characters;
    public WeaponCatalogItemDto[] weapons;
}

[Serializable]
public class BuyCharacterRequest
{
    public int characterIndex;
}

[Serializable]
public class SelectCharacterRequest
{
    public int characterIndex;
}

[Serializable]
public class UpgradeWeaponRequest
{
    public string weaponId;
}

// ──── Quests & Daily Check-In DTOs ────

[Serializable]
public class DailyQuestItemDto
{
    public string id;
    public string title;
    public int progress;
    public int target;
    public int rewardGold;
    public bool claimed;
    public bool canClaim;
}

[Serializable]
public class QuestsStateDto
{
    public string dailyDate;
    public int checkInStreak;
    public bool checkedInToday;
    public int nextCheckInDay;
    public int[] checkInRewards;
    public bool hasClaimableReward;
    public DailyQuestItemDto[] quests;
}

[Serializable]
public class QuestProgressRequest
{
    public int killsDelta;
    public int winsDelta;
    public int upgradesDelta;
}

[Serializable]
public class QuestProgressResponse
{
    public QuestsStateDto questsState;
}

[Serializable]
public class QuestClaimRequest
{
    public string questId;
}

[Serializable]
public class QuestRewardResponse
{
    public UserProfileDto profile;
    public QuestsStateDto questsState;
    public int rewardGold;
}

// ──── Remote Config DTOs ────

[Serializable]
public class WeaponRemoteConfigDto
{
    public float fireRate = 0.4f;
    public int maxAmmo = 10;
    public float reloadTime = 1.0f;
    public float damageMultiplier = 1.0f;
}

[Serializable]
public class GameRemoteConfigDto
{
    public string eventBannerText = "";
    public float goldMultiplier = 1.0f;
    public int upgradeGoldPerPoint = 20;
    public float attackPerPoint = 5f;
    public float hpPerPoint = 20f;
    public float defendPerPoint = 2f;
    public float enemyHpMultiplier = 1.0f;
    public float enemyDamageMultiplier = 1.0f;
    public WeaponRemoteConfigDto pistol = new WeaponRemoteConfigDto { fireRate = 0.4f, maxAmmo = 10, reloadTime = 1.0f, damageMultiplier = 1.0f };
    public WeaponRemoteConfigDto rifle = new WeaponRemoteConfigDto { fireRate = 0.15f, maxAmmo = 30, reloadTime = 2.0f, damageMultiplier = 1.0f };
    public WeaponRemoteConfigDto shotgun = new WeaponRemoteConfigDto { fireRate = 1.2f, maxAmmo = 20, reloadTime = 2.0f, damageMultiplier = 1.0f };
}

// ──── Forgot Password & Google OAuth DTOs ────

[Serializable]
public class ForgotPasswordRequest
{
    public string email;
}

[Serializable]
public class ConfirmForgotPasswordRequest
{
    public string email;
    public string code;
    public string newPassword;
}

[Serializable]
public class MessageResponse
{
    public string message;
}

[Serializable]
public class OAuthConfigResponse
{
    public string cognitoDomain;
    public string clientId;
    public string redirectUri;
    public bool googleEnabled;
}

[Serializable]
public class GoogleExchangeRequest
{
    public string code;
    public string redirectUri;
    public string codeVerifier;
}

[Serializable]
public class PendingOAuthPayload
{
    public string code;
    public string codeVerifier;
    public string redirectUri;
}

// ──── Match Session Anti-Cheat DTOs ────

[Serializable]
public class MatchStartRequest
{
    public int level;
}

[Serializable]
public class MatchStartResponse
{
    public string matchId;
    public int level;
    public long startedAtMs;
    public int minDurationSeconds;
}

[Serializable]
public class MatchFinishRequest
{
    public string matchId;
    public bool isWin;
    public int zombiesKilled;
    public int survivalSeconds;
}

[Serializable]
public class MatchFinishResponse
{
    public bool verified;
    public int earnedGold;
    public int unlockedLevel;
    public int elapsedSeconds;
    public UserProfileDto profile;
}

// ──── Game Analytics DTOs ────

[Serializable]
public class AnalyticsEventDto
{
    public string eventType;
    public int level;
    public int wave;
    public int survivalSeconds;
    public int zombiesKilled;
    public string cardName;
    public int cardLevel;
    public bool isBuff;
    public string weaponName;
    public bool isWin;
    public string matchId;
    public string clientVersion;
}

[Serializable]
public class AnalyticsBatchRequest
{
    public AnalyticsEventDto[] events;
}
