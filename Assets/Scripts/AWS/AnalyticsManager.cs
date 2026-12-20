using UnityEngine;

public static class AnalyticsManager
{
    public static async void TrackEvent(
        string eventType,
        int level = 0,
        int wave = 0,
        int survivalSeconds = 0,
        int zombiesKilled = 0,
        string cardName = "",
        int cardLevel = 0,
        bool isBuff = false,
        string weaponName = "",
        bool isWin = false,
        string matchId = "")
    {
        if (string.IsNullOrEmpty(eventType)) return;
        if (AwsAuthManager.Instance == null || !AwsAuthManager.Instance.IsLoggedIn)
            return;

        try
        {
            var payload = new AnalyticsEventDto
            {
                eventType = eventType,
                level = level,
                wave = wave,
                survivalSeconds = survivalSeconds,
                zombiesKilled = zombiesKilled,
                cardName = cardName ?? "",
                cardLevel = cardLevel,
                isBuff = isBuff,
                weaponName = weaponName ?? "",
                isWin = isWin,
                matchId = matchId ?? "",
                clientVersion = Application.version ?? "1.2"
            };

            var res = await AwsApiClient.PostAsync<MessageResponse>(
                "/analytics/event",
                payload,
                requiresAuth: true
            );

            if (!res.Success)
            {
                Debug.LogWarning($"[Analytics] Event '{eventType}' failed: {res.ErrorMessage}");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[Analytics] Exception tracking '{eventType}': {ex.Message}");
        }
    }
}
