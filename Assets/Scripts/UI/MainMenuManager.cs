using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject PanelStatus;
    [Header("UI Name Input")]
    [SerializeField] private GameObject nameInputPanel;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button submitNameButton;
    [SerializeField] private TextMeshProUGUI statusText;
    [Header("Profile Stats")]
    [SerializeField] private TextMeshProUGUI usernameText;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private Image profileAvatarImage;

    [Header("Level Selection UI")]
    [SerializeField] private Transform levelsContent;

    private void Start()
    {
        if (DataGame.Instance != null)
            DataGame.Instance.OnProfileUpdated += HandleProfileUpdated;

        if (AwsAuthManager.Instance != null && AwsAuthManager.Instance.IsLoggedIn)
        {
            CheckUserData();
        }
        else
        {
            Debug.LogError("[AWS] No user is logged in!");
        }

        if (submitNameButton != null)
        {
            submitNameButton.onClick.AddListener(OnSubmitName);
        }

        if (nameInputField != null)
        {
            nameInputField.characterLimit = 15; // Giới hạn 15 ký tự
            nameInputField.onValidateInput += ValidateNameInput; // Lọc ký tự khi gõ
            nameInputField.onSubmit.AddListener(_ =>
            {
                if (submitNameButton != null && submitNameButton.interactable)
                    OnSubmitName();
            });
        }

        // Gắn toàn bộ UI Nhóm 1 (BXH, Cửa Hàng 9 nhân vật + 3 súng, Điểm danh & Nhiệm vụ, Event Banner)
        Group1MainMenuUI.AttachToMainMenu(this);
    }

    private void OnDestroy()
    {
        if (DataGame.Instance != null)
            DataGame.Instance.OnProfileUpdated -= HandleProfileUpdated;
    }

    private void HandleProfileUpdated()
    {
        UpdateProfileUI();
        SetupLevelButtons();
    }

    public TMP_FontAsset GetUIFont()
    {
        if (usernameText != null && usernameText.font != null) return usernameText.font;
        if (coinText != null && coinText.font != null) return coinText.font;
        return null;
    }

    private char ValidateNameInput(string text, int charIndex, char addedChar)
    {
        if (char.IsLetterOrDigit(addedChar) && addedChar < 128)
        {
            return addedChar;
        }
        return '\0';
    }

    private void CheckUserData()
    {
        // Ẩn panel nhập tên trước
        if (nameInputPanel != null) nameInputPanel.SetActive(false);

        if (DataGame.Instance != null)
        {
            if (DataGame.Instance.HasProfile)
            {
                Debug.Log($"Welcome back, {DataGame.Instance.Username}!");
                UpdateProfileUI();

                SetupLevelButtons();
            }
            else
            {
                Debug.Log("New user detected (No profile in DataGame), opening name input panel.");
                if (nameInputPanel != null) nameInputPanel.SetActive(true);
            }
        }
        else
        {
            Debug.LogError("DataGame Singleton không tồn tại! Hãy chắc chắn đã chạy từ Scene Loading.");
        }
    }

    private async void OnSubmitName()
    {
        if (nameInputField == null || submitNameButton == null) return;

        string username = nameInputField.text.Trim();
        if (string.IsNullOrEmpty(username))
        {
            SetStatus("Tên không được để trống!", Color.red);
            return;
        }

        if (username.Length < 3 || username.Length > 15)
        {
            SetStatus("Tên phải từ 3 đến 15 ký tự!", Color.red);
            return;
        }

        // Tạm khóa nút để tránh spam
        submitNameButton.interactable = false;
        SetStatus("Đang tạo hồ sơ chiến binh...", Color.yellow);

        var result = await AwsApiClient.PostAsync<ProfileResponse>(
            "/profile",
            new CreateProfileRequest { username = username },
            requiresAuth: true
        );

        if (result.Success && result.Data != null && result.Data.profile != null)
        {
            SetStatus("Tạo thành công!", Color.green);
            Debug.Log("[AWS] User data created successfully.");

            if (DataGame.Instance != null)
            {
                DataGame.Instance.ApplyProfileDto(result.Data.profile);
            }

            if (nameInputPanel != null) nameInputPanel.SetActive(false);
            UpdateProfileUI();
            SetupLevelButtons();
            Group1MainMenuUI.AttachToMainMenu(this);
        }
        else
        {
            string err = string.IsNullOrEmpty(result.ErrorMessage)
                ? "Tạo nhân vật thất bại!"
                : result.ErrorMessage;
            SetStatus(err, Color.red);
            submitNameButton.interactable = true;
            Debug.LogWarning("[AWS] Create profile failed: " + err);
        }
    }

    private void SetupLevelButtons()
    {
        if (levelsContent == null) return;

        int currentLevel = 1;
        if (DataGame.Instance != null && DataGame.Instance.HasProfile)
        {
            currentLevel = DataGame.Instance.CurrentLevel;
        }

        // Lặp qua tất cả các button level (Lv1, Lv2,...)
        for (int i = 0; i < levelsContent.childCount; i++)
        {
            Transform levelBtn = levelsContent.GetChild(i);
            int levelOfButton = i + 1; // Nút đầu tiên là Level 1

            Transform bgTransform = levelBtn.Find("Bg");
            Transform lockTransform = levelBtn.Find("Lock");
            Transform badgeTransform = levelBtn.Find("StateBadge");

            if (bgTransform == null || lockTransform == null) continue;

            // Lấy toàn bộ component Image nằm trong Bg (kể cả các child của Bg)
            Image[] bgImages = bgTransform.GetComponentsInChildren<Image>(true);
            Image badgeImg = badgeTransform != null ? badgeTransform.GetComponent<Image>() : null;
            TextMeshProUGUI badgeTxt = badgeTransform != null ? badgeTransform.GetComponentInChildren<TextMeshProUGUI>(true) : null;

            if (levelOfButton < currentLevel)
            {
                // Màn đã qua: ảnh sáng rõ, ẩn Khóa, badge xanh ngọc
                SetImagesColor(bgImages, Color.white);
                lockTransform.gameObject.SetActive(false);
                if (badgeImg != null) badgeImg.color = new Color(0.14f, 0.56f, 0.35f, 1f);
                if (badgeTxt != null) { badgeTxt.text = "ĐÃ QUA • CHƠI LẠI"; badgeTxt.color = Color.white; }
            }
            else if (levelOfButton == currentLevel)
            {
                // Màn hiện tại: ảnh sáng nổi bật, ẩn Khóa, badge vàng hổ phách
                SetImagesColor(bgImages, Color.white);
                lockTransform.gameObject.SetActive(false);
                if (badgeImg != null) badgeImg.color = new Color(0.84f, 0.54f, 0.07f, 1f);
                if (badgeTxt != null) { badgeTxt.text = "CHIẾN NGAY"; badgeTxt.color = Color.white; }
            }
            else
            {
                // Màn chưa tới: làm tối nhẹ để vẫn thấy nền bản đồ, hiện Khóa
                SetImagesColor(bgImages, new Color(0.32f, 0.35f, 0.42f, 1f));
                lockTransform.gameObject.SetActive(true);
                if (badgeImg != null) badgeImg.color = new Color(0.16f, 0.19f, 0.25f, 1f);
                if (badgeTxt != null) { badgeTxt.text = "CHƯA MỞ KHÓA"; badgeTxt.color = new Color(0.62f, 0.68f, 0.76f, 1f); }
            }

            Button btn = levelBtn.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                if (levelOfButton <= currentLevel)
                {
                    btn.onClick.AddListener(() => StartThisLevel("Level" + levelOfButton));
                }
            }
        }
    }

    private void SetImagesColor(Image[] images, Color color)
    {
        foreach (Image img in images)
        {
            img.color = color;
        }
    }

    private void SetStatus(string msg, Color color)
    {
        if (PanelStatus != null) PanelStatus.SetActive(true);
        if (statusText != null)
        {
            statusText.text = msg;
            statusText.color = color;
        }
    }

    public void StartThisLevel(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName) && sceneName.StartsWith("Level") &&
            int.TryParse(sceneName.Replace("Level", ""), out int levelNum))
        {
            MatchTracker.StartMatchSession(levelNum);
        }
        SceneManager.LoadScene(sceneName);
    }

    public void Logout()
    {
        if (AwsAuthManager.Instance != null)
        {
            AwsAuthManager.Instance.SignOut();
        }
    }

    public void UpdateProfileUI()
    {
        if (DataGame.Instance != null && DataGame.Instance.HasProfile)
        {
            if (usernameText != null) usernameText.text = DataGame.Instance.Username;
            if (coinText != null) coinText.text = DataGame.Instance.Gold.ToString("N0");
            if (profileAvatarImage != null)
            {
                Sprite sp = Resources.Load<Sprite>("UI/soldier_avatar");
                if (sp != null)
                {
                    profileAvatarImage.sprite = sp;
                    profileAvatarImage.preserveAspect = true;
                }
            }
        }
    }
}
