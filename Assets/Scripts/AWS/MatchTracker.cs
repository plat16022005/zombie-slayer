using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MatchTracker
{
    public static int ZombiesKilled { get; private set; }
    public static float SurvivalSeconds { get; private set; }
    public static int CurrentLevelNumber { get; private set; } = 1;
    public static string ActiveMatchId { get; private set; } = "";

    private static bool hasSubmitted = false;
    private static bool hasFinishedSession = false;
    private static bool isStartingSession = false;
    private static int sessionStartedForLevel = -1;

    public static void ResetForCurrentScene()
    {
        ZombiesKilled = 0;
        SurvivalSeconds = 0f;
        hasSubmitted = false;
        hasFinishedSession = false;

        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName.StartsWith("Level") && int.TryParse(sceneName.Replace("Level", ""), out int lvl))
            CurrentLevelNumber = Mathf.Max(1, lvl);
        else
            CurrentLevelNumber = 1;

        if (sessionStartedForLevel != CurrentLevelNumber)
        {
            ActiveMatchId = "";
            sessionStartedForLevel = -1;
        }
    }

    public static async void StartMatchSession(int level)
    {
        if (level < 1) level = 1;
        if (AwsAuthManager.Instance == null || !AwsAuthManager.Instance.IsLoggedIn)
            return;

        if (isStartingSession && sessionStartedForLevel == level)
            return;

        isStartingSession = true;
        sessionStartedForLevel = level;
        hasFinishedSession = false;
        ActiveMatchId = "";

        try
        {
            var res = await AwsApiClient.PostAsync<MatchStartResponse>(
                "/match/start",
                new MatchStartRequest { level = level },
                requiresAuth: true
            );

            if (res.Success && res.Data != null && !string.IsNullOrEmpty(res.Data.matchId))
            {
                ActiveMatchId = res.Data.matchId;
                Debug.Log($"[MatchTracker] Session started: matchId={ActiveMatchId}, level={level}");
            }
            else
            {
                Debug.LogWarning($"[MatchTracker] Start match session failed: {res.ErrorMessage}");
            }
        }
        finally
        {
            isStartingSession = false;
        }
    }

    public static void EnsureMatchSessionStarted()
    {
        if (string.IsNullOrEmpty(ActiveMatchId) && !isStartingSession)
        {
            StartMatchSession(CurrentLevelNumber);
        }
    }

    public static async Task<MatchFinishResponse> FinishMatchSessionAsync(bool isWin, Action<MatchFinishResponse> onComplete = null)
    {
        if (hasFinishedSession) return null;
        if (AwsAuthManager.Instance == null || !AwsAuthManager.Instance.IsLoggedIn)
            return null;

        // Wait briefly if /match/start is still in-flight
        int waitTicks = 0;
        while (string.IsNullOrEmpty(ActiveMatchId) && isStartingSession && waitTicks < 30)
        {
            await Task.Delay(100);
            waitTicks++;
        }

        if (string.IsNullOrEmpty(ActiveMatchId))
        {
            Debug.LogWarning("[MatchTracker] Cannot finish match session: ActiveMatchId is empty.");
            return null;
        }

        hasFinishedSession = true;
        string matchIdToFinish = ActiveMatchId;

        var res = await AwsApiClient.PostAsync<MatchFinishResponse>(
            "/match/finish",
            new MatchFinishRequest
            {
                matchId = matchIdToFinish,
                isWin = isWin,
                zombiesKilled = ZombiesKilled,
                survivalSeconds = Mathf.FloorToInt(SurvivalSeconds)
            },
            requiresAuth: true
        );

        ActiveMatchId = "";
        sessionStartedForLevel = -1;

        if (res.Success && res.Data != null)
        {
            Debug.Log($"[MatchTracker] Match verified! EarnedGold={res.Data.earnedGold}, UnlockedLevel={res.Data.unlockedLevel}");
            if (res.Data.profile != null && DataGame.Instance != null)
            {
                DataGame.Instance.ApplyProfileDto(res.Data.profile);
            }
            onComplete?.Invoke(res.Data);
            return res.Data;
        }

        Debug.LogWarning($"[MatchTracker] Finish match session failed: {res.ErrorMessage}");
        return null;
    }

    public static void RegisterZombieKill()
    {
        ZombiesKilled++;
    }

    public static void AddSurvivalTime(float deltaTime)
    {
        if (deltaTime > 0f && !hasSubmitted)
            SurvivalSeconds += deltaTime;
    }

    public static int CalculateScore(bool isWin)
    {
        int seconds = Mathf.FloorToInt(SurvivalSeconds);
        int baseScore = ZombiesKilled * 10 + seconds * 2 + (isWin ? 500 : 0);
        int levelBonus = (CurrentLevelNumber - 1) * (isWin ? 200 : 50);
        return Mathf.Max(0, baseScore + levelBonus);
    }

    public static async void SubmitMatchResult(bool isWin)
    {
        if (hasSubmitted) return;
        hasSubmitted = true;

        if (AwsAuthManager.Instance == null || !AwsAuthManager.Instance.IsLoggedIn)
            return;

        int score = CalculateScore(isWin);
        int kills = ZombiesKilled;
        int survival = Mathf.FloorToInt(SurvivalSeconds);
        int level = CurrentLevelNumber;

        Debug.Log($"[MatchTracker] Submitting match: Score={score}, Kills={kills}, Time={survival}s, Lv={level}, Win={isWin}");

        var lbTask = AwsApiClient.PostAsync<LeaderboardSubmitResponse>(
            "/leaderboard/submit",
            new LeaderboardSubmitRequest
            {
                score = score,
                zombiesKilled = kills,
                survivalSeconds = survival,
                level = level,
                isWin = isWin
            },
            requiresAuth: true
        );

        var questTask = AwsApiClient.PostAsync<QuestProgressResponse>(
            "/quests/progress",
            new QuestProgressRequest
            {
                killsDelta = kills,
                winsDelta = isWin ? 1 : 0,
                upgradesDelta = 0
            },
            requiresAuth: true
        );

        var lbResult = await lbTask;
        if (lbResult.Success)
            Debug.Log($"[MatchTracker] Leaderboard submitted (NewBest={lbResult.Data?.isNewBest})");
        else
            Debug.LogWarning($"[MatchTracker] Leaderboard submit failed: {lbResult.ErrorMessage}");

        var questResult = await questTask;
        if (!questResult.Success)
            Debug.LogWarning($"[MatchTracker] Quest progress failed: {questResult.ErrorMessage}");
    }
}
