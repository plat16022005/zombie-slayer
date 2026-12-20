using System;
using UnityEngine;

public class RemoteConfigManager : MonoBehaviour
{
    public static RemoteConfigManager Instance { get; private set; }

    public GameRemoteConfigDto Config { get; private set; } = new GameRemoteConfigDto();
    public bool IsLoaded { get; private set; } = false;

    public static RemoteConfigManager EnsureInstance()
    {
        if (Instance != null) return Instance;

        RemoteConfigManager existing = FindFirstObjectByType<RemoteConfigManager>();
        if (existing != null)
        {
            Instance = existing;
            return existing;
        }

        GameObject go = new GameObject("RemoteConfigManager");
        Instance = go.AddComponent<RemoteConfigManager>();
        DontDestroyOnLoad(go);
        return Instance;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    public async void LoadConfigAsync(Action onComplete = null)
    {
        try
        {
            var result = await AwsApiClient.GetAsync<GameRemoteConfigDto>("/config", requiresAuth: false);
            if (result.Success && result.Data != null)
            {
                SanitizeConfig(result.Data);
                Config = result.Data;
                IsLoaded = true;
                Debug.Log($"[RemoteConfig] Loaded successfully! Gold x{Config.goldMultiplier}, EnemyHP x{Config.enemyHpMultiplier}");
            }
            else
            {
                Debug.LogWarning($"[RemoteConfig] Using default config ({result.ErrorMessage})");
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[RemoteConfig] Exception fallback to default: {ex.Message}");
        }
        finally
        {
            onComplete?.Invoke();
        }
    }

    public WeaponRemoteConfigDto GetWeaponConfig(string weaponId)
    {
        if (Config == null) return null;
        switch ((weaponId ?? "").ToLowerInvariant())
        {
            case "pistol": return Config.pistol;
            case "rifle": return Config.rifle;
            case "shotgun": return Config.shotgun;
            default: return null;
        }
    }

    private static void SanitizeConfig(GameRemoteConfigDto cfg)
    {
        if (cfg.goldMultiplier <= 0f) cfg.goldMultiplier = 1f;
        if (cfg.upgradeGoldPerPoint <= 0) cfg.upgradeGoldPerPoint = 20;
        if (cfg.attackPerPoint <= 0f) cfg.attackPerPoint = 5f;
        if (cfg.hpPerPoint <= 0f) cfg.hpPerPoint = 20f;
        if (cfg.defendPerPoint <= 0f) cfg.defendPerPoint = 2f;
        if (cfg.enemyHpMultiplier <= 0f) cfg.enemyHpMultiplier = 1f;
        if (cfg.enemyDamageMultiplier <= 0f) cfg.enemyDamageMultiplier = 1f;

        if (cfg.pistol == null) cfg.pistol = new WeaponRemoteConfigDto { fireRate = 0.4f, maxAmmo = 10, reloadTime = 1.0f, damageMultiplier = 1f };
        if (cfg.rifle == null) cfg.rifle = new WeaponRemoteConfigDto { fireRate = 0.15f, maxAmmo = 30, reloadTime = 2.0f, damageMultiplier = 1f };
        if (cfg.shotgun == null) cfg.shotgun = new WeaponRemoteConfigDto { fireRate = 1.2f, maxAmmo = 20, reloadTime = 2.0f, damageMultiplier = 1f };

        if (cfg.pistol.damageMultiplier <= 0f) cfg.pistol.damageMultiplier = 1f;
        if (cfg.rifle.damageMultiplier <= 0f) cfg.rifle.damageMultiplier = 1f;
        if (cfg.shotgun.damageMultiplier <= 0f) cfg.shotgun.damageMultiplier = 1f;
    }
}
