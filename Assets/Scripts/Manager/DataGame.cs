using System;
using UnityEngine;

public class DataGame : MonoBehaviour
{
    public static DataGame Instance { get; private set; }

    public event Action OnProfileUpdated;

    public bool HasProfile { get; private set; } = false;

    // Thông số cơ bản
    public string Username { get; private set; }
    public float Attack { get; private set; }
    public float MaxHp { get; private set; }
    public float Speed { get; private set; }
    public float Defend { get; private set; }
    public int Gold { get; private set; }
    public int CurrentLevel { get; private set; }

    // Cửa hàng Nhân vật & Nâng cấp Vũ khí
    public int SelectedCharacterIndex { get; private set; } = 0;
    public int[] UnlockedCharacters { get; private set; } = new int[] { 0 };
    public int PistolLevel { get; private set; } = 1;
    public int RifleLevel { get; private set; } = 1;
    public int ShotgunLevel { get; private set; } = 1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool IsCharacterUnlocked(int index)
    {
        if (index == 0) return true;
        if (UnlockedCharacters == null) return false;
        for (int i = 0; i < UnlockedCharacters.Length; i++)
        {
            if (UnlockedCharacters[i] == index) return true;
        }
        return false;
    }

    public int GetWeaponLevel(string weaponId)
    {
        switch ((weaponId ?? "").ToLowerInvariant())
        {
            case "pistol": return Mathf.Max(1, PistolLevel);
            case "rifle": return Mathf.Max(1, RifleLevel);
            case "shotgun": return Mathf.Max(1, ShotgunLevel);
            default: return 1;
        }
    }

    /// <summary>
    /// Fetch dữ liệu từ AWS API dựa trên phiên đăng nhập hiện tại.
    /// Gọi callback sau khi hoàn thành.
    /// </summary>
    public async void LoadUserData(Action onComplete)
    {
        if (AwsAuthManager.Instance == null || !AwsAuthManager.Instance.IsLoggedIn)
        {
            Debug.LogError("[AWS] Chưa đăng nhập, không thể tải dữ liệu.");
            HasProfile = false;
            onComplete?.Invoke();
            return;
        }

        var result = await AwsApiClient.GetAsync<ProfileGetResponse>("/profile", requiresAuth: true);
        if (result.Success && result.Data != null && result.Data.exists && result.Data.profile != null)
        {
            ApplyProfileDto(result.Data.profile);
            Debug.Log($"[AWS] Đã tải xong dữ liệu người chơi: {Username} (Lv.{CurrentLevel}, Gold={Gold})");
        }
        else if (result.Success)
        {
            HasProfile = false;
            Debug.Log("[AWS] Không tìm thấy hồ sơ người chơi trên DynamoDB (người dùng mới).");
        }
        else
        {
            HasProfile = false;
            Debug.LogError("[AWS] Lỗi khi tải dữ liệu người chơi: " + result.ErrorMessage);
        }

        onComplete?.Invoke();
    }

    public void ApplyProfileDto(UserProfileDto dto)
    {
        if (dto == null) return;

        SelectedCharacterIndex = Mathf.Clamp(dto.selectedCharacterIndex, 0, 8);
        UnlockedCharacters = (dto.unlockedCharacters != null && dto.unlockedCharacters.Length > 0)
            ? dto.unlockedCharacters
            : new int[] { 0 };
        PistolLevel = Mathf.Max(1, dto.pistolLevel);
        RifleLevel = Mathf.Max(1, dto.rifleLevel);
        ShotgunLevel = Mathf.Max(1, dto.shotgunLevel);

        UpdateProfileData(
            dto.username ?? "",
            dto.attack,
            dto.maxHp,
            dto.speed,
            dto.defend,
            dto.gold,
            dto.currentLevel > 0 ? dto.currentLevel : 1
        );
    }

    public void UpdateProfileData(string username, float attack, float maxHp, float speed, float defend, int gold, int currentLevel)
    {
        HasProfile = true;
        Username = username;
        Attack = attack;
        MaxHp = maxHp;
        Speed = speed;
        Defend = defend;
        Gold = gold;
        CurrentLevel = currentLevel;
        OnProfileUpdated?.Invoke();
    }

    public void ClearProfile()
    {
        HasProfile = false;
        Username = "";
        Attack = 0f;
        MaxHp = 0f;
        Speed = 0f;
        Defend = 0f;
        Gold = 0;
        CurrentLevel = 1;
        SelectedCharacterIndex = 0;
        UnlockedCharacters = new int[] { 0 };
        PistolLevel = 1;
        RifleLevel = 1;
        ShotgunLevel = 1;
        OnProfileUpdated?.Invoke();
    }

    public void UnlockLevel(int newLevel)
    {
        Debug.LogWarning("[DataGame] UnlockLevel đã được chuyển sang xác thực máy chủ qua POST /match/finish.");
    }

    public void AddGold(int amount)
    {
        Debug.LogWarning("[DataGame] AddGold đã được chuyển sang xác thực máy chủ qua POST /match/finish.");
    }
}
