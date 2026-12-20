using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeUIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject upgradePanel; // Kéo Panel Nâng cấp vào đây

    [Header("Audio")]
    public AudioClip successSound;
    public AudioClip errorSound;
    private AudioSource audioSource;

    [Header("Cấu hình Tăng Chỉ Số / 1 Điểm")]
    public float attackPerPoint = 5f;
    public float hpPerPoint = 20f;
    public float defendPerPoint = 2f;
    public int goldPerPoint = 20;

    [Header("UI Text - Hiện tại (Gốc)")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI baseAttackText;
    public TextMeshProUGUI baseHpText;
    public TextMeshProUGUI baseDefendText;

    [Header("UI Text - Sau khi cộng")]
    public TextMeshProUGUI newAttackText;
    public TextMeshProUGUI newHpText;
    public TextMeshProUGUI newDefendText;

    [Header("UI Text - Thông tin khác")]
    public TextMeshProUGUI totalPointsText; // Hiển thị số điểm đang tiêu tốn
    public TextMeshProUGUI totalCostText;   // Hiển thị tổng vàng cần tiêu
    public TextMeshProUGUI warningText;     // Hiển thị cảnh báo (VD: Thiếu vàng)

    // Lưu trữ số điểm TẠM THỜI mà người chơi đang cộng thêm
    private int addedAttackPoints = 0;
    private int addedHpPoints = 0;
    private int addedDefendPoints = 0;
    private bool isSubmitting = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    private void OnEnable()
    {
        if (RemoteConfigManager.Instance != null && RemoteConfigManager.Instance.Config != null)
        {
            var cfg = RemoteConfigManager.Instance.Config;
            if (cfg.attackPerPoint > 0f) attackPerPoint = cfg.attackPerPoint;
            if (cfg.hpPerPoint > 0f) hpPerPoint = cfg.hpPerPoint;
            if (cfg.defendPerPoint > 0f) defendPerPoint = cfg.defendPerPoint;
            if (cfg.upgradeGoldPerPoint > 0) goldPerPoint = cfg.upgradeGoldPerPoint;
        }
        ResetPoints();
        UpdateUI();
    }

    public void ResetPoints()
    {
        addedAttackPoints = 0;
        addedHpPoints = 0;
        addedDefendPoints = 0;
        if (warningText != null) warningText.text = "";
        UpdateUI();
    }

    // ================= BUTTON ACTIONS ================= //

    public void IncreaseAttack()
    {
        addedAttackPoints++;
        UpdateUI();
    }

    public void DecreaseAttack()
    {
        if (addedAttackPoints > 0)
        {
            addedAttackPoints--;
            UpdateUI();
        }
    }

    public void IncreaseHp()
    {
        addedHpPoints++;
        UpdateUI();
    }

    public void DecreaseHp()
    {
        if (addedHpPoints > 0)
        {
            addedHpPoints--;
            UpdateUI();
        }
    }

    public void IncreaseDefend()
    {
        addedDefendPoints++;
        UpdateUI();
    }

    public void DecreaseDefend()
    {
        if (addedDefendPoints > 0)
        {
            addedDefendPoints--;
            UpdateUI();
        }
    }

    // ================= XỬ LÝ GIAO DIỆN ================= //

    private void UpdateUI()
    {
        if (DataGame.Instance == null) return;

        // Chỉ số gốc
        float baseAtk = DataGame.Instance.Attack;
        float baseHp = DataGame.Instance.MaxHp;
        float baseDef = DataGame.Instance.Defend;
        int currentGold = DataGame.Instance.Gold;

        // Chỉ số mới sau khi cộng tạm thời
        float newAtk = baseAtk + (addedAttackPoints * attackPerPoint);
        float newHp = baseHp + (addedHpPoints * hpPerPoint);
        float newDef = baseDef + (addedDefendPoints * defendPerPoint);

        // Chi phí
        int totalPoints = addedAttackPoints + addedHpPoints + addedDefendPoints;
        int totalCost = totalPoints * goldPerPoint;

        // Cập nhật Text Gốc
        if (baseAttackText != null) baseAttackText.text = baseAtk.ToString();
        if (baseHpText != null) baseHpText.text = baseHp.ToString();
        if (baseDefendText != null) baseDefendText.text = baseDef.ToString();
        if (goldText != null) goldText.text = currentGold.ToString();

        // Cập nhật Text Mới
        if (newAttackText != null) newAttackText.text = newAtk.ToString();
        if (newHpText != null) newHpText.text = newHp.ToString();
        if (newDefendText != null) newDefendText.text = newDef.ToString();

        // Cập nhật chi phí
        if (totalPointsText != null) totalPointsText.text = totalPoints.ToString();
        if (totalCostText != null) totalCostText.text = "-" + totalCost.ToString();

        // Cảnh báo Vàng
        if (warningText != null)
        {
            if (currentGold < totalCost)
            {
                int missingGold = totalCost - currentGold;
                warningText.text = $"<color=red>Không đủ Vàng! Còn thiếu {missingGold} Vàng.</color>";
            }
            else
            {
                warningText.text = ""; // Xóa cảnh báo nếu đủ tiền
            }
        }
    }

    // ================= XÁC NHẬN NÂNG CẤP ================= //

    public async void ConfirmUpgrade()
    {
        if (isSubmitting) return;
        if (DataGame.Instance == null) return;

        int totalPoints = addedAttackPoints + addedHpPoints + addedDefendPoints;
        if (totalPoints == 0)
        {
            if (warningText != null) warningText.text = "<color=yellow>Bạn chưa cộng điểm nào!</color>";
            PlaySound(errorSound);
            return;
        }

        int totalCost = totalPoints * goldPerPoint;

        if (DataGame.Instance.Gold < totalCost)
        {
            int missingGold = totalCost - DataGame.Instance.Gold;
            if (warningText != null) warningText.text = $"<color=red>Không đủ Vàng! Còn thiếu {missingGold} Vàng.</color>";
            PlaySound(errorSound);
            return;
        }

        isSubmitting = true;
        if (warningText != null) warningText.text = "<color=yellow>Đang lưu nâng cấp...</color>";

        try
        {
            var result = await AwsApiClient.PostAsync<ProfileResponse>(
                "/profile/upgrade",
                new UpgradeRequest
                {
                    attackPoints = addedAttackPoints,
                    hpPoints = addedHpPoints,
                    defendPoints = addedDefendPoints
                },
                requiresAuth: true
            );

            if (result.Success && result.Data != null && result.Data.profile != null)
            {
                DataGame.Instance.ApplyProfileDto(result.Data.profile);

                ResetPoints();
                UpdateUI();

                MainMenuManager mainMenu = FindObjectOfType<MainMenuManager>();
                if (mainMenu != null) mainMenu.UpdateProfileUI();

                if (warningText != null) warningText.text = "<color=green>Nâng cấp thành công!</color>";
                PlaySound(successSound);

                // Cập nhật tiến độ nhiệm vụ ngày (fire-and-forget)
                _ = AwsApiClient.PostAsync<QuestProgressResponse>(
                    "/quests/progress",
                    new QuestProgressRequest { killsDelta = 0, winsDelta = 0, upgradesDelta = 1 },
                    requiresAuth: true
                );
            }
            else
            {
                string err = string.IsNullOrEmpty(result.ErrorMessage) ? "Lỗi khi lưu nâng cấp!" : result.ErrorMessage;
                if (warningText != null) warningText.text = $"<color=red>{err}</color>";
                PlaySound(errorSound);
            }
        }
        finally
        {
            isSubmitting = false;
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
