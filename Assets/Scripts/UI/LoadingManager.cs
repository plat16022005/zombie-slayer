using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    private static readonly string[] CombatTips =
    {
        "Dùng phím Q / E hoặc 1-2-3 để đổi vũ khí nhanh giữa các đợt quái.",
        "Ném lựu đạn (chuột phải / phím I) để dọn sạch bầy zombie đông đúc.",
        "Bấm Shift hoặc U để lướt thoát khỏi vòng vây Boss trong gang tấc.",
        "Ưu tiên kết hợp Aura + Con Quay để tự vệ hiệu quả khi quái áp sát.",
        "Điểm danh đủ 7 ngày liên tiếp để nhận thưởng +1,000 Vàng miễn phí.",
        "Nâng cấp Chuyên Môn và Vũ Khí trong Cửa Hàng để bứt phá Top tuần."
    };

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private Slider progressBar;
    [SerializeField] private Image progressFillImage;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private TextMeshProUGUI versionText;
    [SerializeField] private RectTransform spinnerIcon;
    [SerializeField] private RectTransform logoTransform;

    private bool isDataLoaded = false;
    private bool isConfigLoaded = false;
    private Vector2 logoBasePos;
    private bool hasLogoBasePos = false;
    private int currentTipIndex = 0;
    private float tipTimer = 0f;

    private void Start()
    {
        if (logoTransform != null)
        {
            logoBasePos = logoTransform.anchoredPosition;
            hasLogoBasePos = true;
        }

        if (versionText != null)
        {
            versionText.text = $"PHIÊN BẢN {Application.version}";
        }

        if (tipText != null && CombatTips.Length > 0)
        {
            currentTipIndex = Random.Range(0, CombatTips.Length);
            tipText.text = CombatTips[currentTipIndex];
        }

        UpdateProgressUI(0f);
        if (loadingText != null) loadingText.text = "Đang đồng bộ hồ sơ chiến binh...";

        StartCoroutine(LoadingRoutine());

        RemoteConfigManager rc = RemoteConfigManager.EnsureInstance();
        rc.LoadConfigAsync(() =>
        {
            isConfigLoaded = true;
        });

        if (DataGame.Instance != null)
        {
            DataGame.Instance.LoadUserData(() =>
            {
                isDataLoaded = true;
            });
        }
        else
        {
            Debug.LogError("Không tìm thấy DataGame Singleton trong scene! Hãy chắc chắn đã tạo DataGame.");
            isDataLoaded = true;
        }
    }

    private void Update()
    {
        if (spinnerIcon != null)
        {
            spinnerIcon.Rotate(0f, 0f, -120f * Time.unscaledDeltaTime);
        }

        if (logoTransform != null && hasLogoBasePos)
        {
            float bob = Mathf.Sin(Time.unscaledTime * 2.1f) * 7f;
            logoTransform.anchoredPosition = logoBasePos + new Vector2(0f, bob);
        }

        if (tipText != null && CombatTips.Length > 1)
        {
            tipTimer += Time.unscaledDeltaTime;
            if (tipTimer >= 2.5f)
            {
                tipTimer = 0f;
                currentTipIndex = (currentTipIndex + 1) % CombatTips.Length;
                tipText.text = CombatTips[currentTipIndex];
            }
        }
    }

    private void UpdateProgressUI(float progress)
    {
        progress = Mathf.Clamp01(progress);
        if (progressBar != null) progressBar.value = progress;
        if (progressFillImage != null) progressFillImage.fillAmount = progress;
        if (progressText != null) progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private IEnumerator LoadingRoutine()
    {
        float targetProgress = 0f;
        float currentProgress = 0f;

        // Giai đoạn 1: đồng bộ hồ sơ & cấu hình trận đấu
        while (!isDataLoaded || !isConfigLoaded)
        {
            targetProgress = Mathf.MoveTowards(targetProgress, 0.4f, Time.deltaTime * 0.3f);
            currentProgress = Mathf.Lerp(currentProgress, targetProgress, Time.deltaTime * 5f);
            UpdateProgressUI(currentProgress);
            yield return null;
        }

        while (currentProgress < 0.4f)
        {
            currentProgress = Mathf.MoveTowards(currentProgress, 0.4f, Time.deltaTime * 2f);
            UpdateProgressUI(currentProgress);
            yield return null;
        }

        // Giai đoạn 2: tải căn cứ MainMenu
        if (loadingText != null) loadingText.text = "Đang chuẩn bị căn cứ & kho vũ khí...";

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("MainMenu");
        asyncLoad.allowSceneActivation = false;

        while (!asyncLoad.isDone)
        {
            float sceneProgress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            float finalTarget = Mathf.Lerp(0.4f, 1f, sceneProgress);

            currentProgress = Mathf.MoveTowards(currentProgress, finalTarget, Time.deltaTime * 2f);
            UpdateProgressUI(currentProgress);

            if (currentProgress >= 1f)
            {
                if (loadingText != null) loadingText.text = "Sẵn sàng ra trận!";
                yield return new WaitForSeconds(0.5f);
                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
