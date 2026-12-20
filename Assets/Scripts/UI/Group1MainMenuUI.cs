using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Group1MainMenuUI : MonoBehaviour
{
    private static Group1MainMenuUI activeInstance;

    // ──── Palette (Dark Tactical Theme) ────
    private static readonly Color ColCard        = new Color(0.15f, 0.18f, 0.23f, 1f);
    private static readonly Color ColCardAlt     = new Color(0.12f, 0.14f, 0.19f, 1f);
    private static readonly Color ColBorder      = new Color(0.32f, 0.37f, 0.45f, 0.85f);
    private static readonly Color ColGold        = new Color(0.96f, 0.72f, 0.18f, 1f);
    private static readonly Color ColGoldBtn     = new Color(0.84f, 0.54f, 0.07f, 1f);
    private static readonly Color ColSilver      = new Color(0.78f, 0.82f, 0.88f, 1f);
    private static readonly Color ColBronze      = new Color(0.84f, 0.54f, 0.30f, 1f);
    private static readonly Color ColEmerald     = new Color(0.18f, 0.72f, 0.44f, 1f);
    private static readonly Color ColBlue        = new Color(0.22f, 0.52f, 0.84f, 1f);
    private static readonly Color ColDanger      = new Color(0.82f, 0.24f, 0.24f, 1f);
    private static readonly Color ColMuted       = new Color(0.55f, 0.60f, 0.68f, 1f);
    private static readonly Color ColHighlight   = new Color(0.25f, 0.22f, 0.13f, 1f);
    private static readonly Color ColDisabledBtn = new Color(0.24f, 0.27f, 0.32f, 1f);

    // ──── Tactical Loadout Lookup Table (matches aws-backend/src/shop.mjs) ────
    private static readonly string[] HeroNames = {
        "Tiêu Chuẩn", "Xạ Thủ", "Thiết Giáp", "Đặc Nhiệm", "Quân Y",
        "Cơ Động", "Trinh Sát", "Cảm Tử", "Hỏa Lực"
    };
    private static readonly string[] HeroPerks = {
        "Cân bằng mọi chỉ số",
        "+15% Tốc độ bắn",
        "+25% Phòng thủ",
        "+10% Tất cả chỉ số",
        "Hồi 1% Máu mỗi giây",
        "+15% Tốc độ chạy",
        "+20% EXP nhận được",
        "+20% Máu tối đa",
        "+15% Sát thương"
    };

    [Header("Mode")]
    public bool isSceneBuilt = false;
    public TMP_FontAsset uiFont;

    [Header("HUD References")]
    public GameObject eventBannerObj;
    public TextMeshProUGUI eventBannerText;
    public GameObject eventMultiplierObj;
    public TextMeshProUGUI eventMultiplierText;
    public Button btnOpenLeaderboard;
    public Button btnOpenShop;
    public Button btnOpenQuests;
    public GameObject questBadgeDot;

    [Header("Selected Hero Card")]
    public Image selectedHeroPortrait;
    public Image selectedLoadoutBadge;
    public TextMeshProUGUI selectedHeroNameText;
    public TextMeshProUGUI selectedHeroPerkText;
    public Button btnQuickChangeHero;

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioClip successSound;
    public AudioClip errorSound;
    private AudioSource uiAudioSource;

    [Header("Leaderboard Modal")]
    public GameObject lbModal;
    public Button lbCloseBtn;
    public Button lbRefreshBtn;
    public Button lbGlobalTabBtn;
    public Button lbWeeklyTabBtn;
    public TextMeshProUGUI lbPrizeBanner;
    public TextMeshProUGUI lbStatusText;
    public RectTransform lbListContent;
    public TextMeshProUGUI lbMyRankText;

    [Header("Shop Modal")]
    public GameObject shopModal;
    public Button shopCloseBtn;
    public Button shopCharTabBtn;
    public Button shopWeaponTabBtn;
    public TextMeshProUGUI shopGoldText;
    public TextMeshProUGUI shopStatusText;
    public GameObject shopCharScroll;
    public RectTransform shopCharGrid;
    public GameObject shopWeaponScroll;
    public RectTransform shopWeaponList;

    [Header("Quests & Check-In Modal")]
    public GameObject questModal;
    public Button questCloseBtn;
    public Button questCheckInTabBtn;
    public Button questDailyTabBtn;
    public TextMeshProUGUI questGoldText;
    public TextMeshProUGUI questStatusText;
    public GameObject checkInSection;
    public RectTransform checkInGrid;
    public Button checkInActionBtn;
    public TextMeshProUGUI checkInActionLabel;
    public GameObject dailyQuestSection;
    public RectTransform dailyQuestList;

    private MainMenuManager menuManager;
    private readonly Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();
    private bool listenersBound = false;

    private LeaderboardResponse cachedLeaderboard;
    private bool lbShowWeekly = false;

    private ShopCatalogResponse cachedCatalog;
    private bool shopShowWeapons = false;
    private bool shopBusy = false;

    private QuestsStateDto cachedQuests;
    private bool questShowDaily = false;
    private bool questBusy = false;

    public static void AttachToMainMenu(MainMenuManager manager)
    {
        if (manager == null) return;

        Group1MainMenuUI existing = FindFirstObjectByType<Group1MainMenuUI>(FindObjectsInactive.Include);
        if (existing != null)
        {
            existing.InitWithMenuManager(manager);
            return;
        }

        if (activeInstance != null && activeInstance.menuManager == manager)
        {
            activeInstance.RefreshDynamicData();
            return;
        }

        Debug.LogWarning("[Group1UI] No pre-built Group1MainMenuUI found in MainMenu scene. Run 'Tools -> Zombie Slayer -> Build Group 1 UI in MainMenu' in Unity Editor.");
    }

    public void InitWithMenuManager(MainMenuManager manager)
    {
        menuManager = manager;
        if (uiFont == null && manager != null)
            uiFont = manager.GetUIFont();
        if (uiFont == null)
            uiFont = TMP_Settings.defaultFontAsset;

        activeInstance = this;
        BindListeners();
        EnsureInitialModalStates();
        RefreshDynamicData();
    }

    private void Awake()
    {
        if (activeInstance == null)
            activeInstance = this;

        uiAudioSource = GetComponent<AudioSource>();
        if (uiAudioSource == null)
        {
            uiAudioSource = gameObject.AddComponent<AudioSource>();
            uiAudioSource.playOnAwake = false;
        }

        if (isSceneBuilt)
        {
            BindListeners();
            EnsureInitialModalStates();
        }
    }

    private void OnEnable()
    {
        if (DataGame.Instance != null)
            DataGame.Instance.OnProfileUpdated += HandleProfileUpdated;
    }

    private void OnDisable()
    {
        if (DataGame.Instance != null)
            DataGame.Instance.OnProfileUpdated -= HandleProfileUpdated;
    }

    private void OnDestroy()
    {
        if (activeInstance == this) activeInstance = null;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (lbModal != null && lbModal.activeSelf) lbModal.SetActive(false);
            else if (shopModal != null && shopModal.activeSelf) shopModal.SetActive(false);
            else if (questModal != null && questModal.activeSelf) questModal.SetActive(false);
        }
    }

    private void EnsureInitialModalStates()
    {
        if (lbModal != null) lbModal.SetActive(false);
        if (shopModal != null) shopModal.SetActive(false);
        if (questModal != null) questModal.SetActive(false);
        if (questBadgeDot != null) questBadgeDot.SetActive(false);
    }

    private void BindListeners()
    {
        if (listenersBound) return;
        listenersBound = true;

        // HUD buttons
        if (btnOpenLeaderboard != null)
        {
            btnOpenLeaderboard.onClick.RemoveAllListeners();
            btnOpenLeaderboard.onClick.AddListener(OpenLeaderboardModal);
        }
        if (btnOpenShop != null)
        {
            btnOpenShop.onClick.RemoveAllListeners();
            btnOpenShop.onClick.AddListener(OpenShopModal);
        }
        if (btnOpenQuests != null)
        {
            btnOpenQuests.onClick.RemoveAllListeners();
            btnOpenQuests.onClick.AddListener(OpenQuestsModal);
        }
        if (btnQuickChangeHero != null)
        {
            btnQuickChangeHero.onClick.RemoveAllListeners();
            btnQuickChangeHero.onClick.AddListener(() =>
            {
                shopShowWeapons = false;
                OpenShopModal();
            });
        }

        // Leaderboard buttons
        if (lbCloseBtn != null)
        {
            lbCloseBtn.onClick.RemoveAllListeners();
            lbCloseBtn.onClick.AddListener(() => { if (lbModal != null) lbModal.SetActive(false); });
        }
        if (lbRefreshBtn != null)
        {
            lbRefreshBtn.onClick.RemoveAllListeners();
            lbRefreshBtn.onClick.AddListener(FetchLeaderboardAsync);
        }
        if (lbGlobalTabBtn != null)
        {
            lbGlobalTabBtn.onClick.RemoveAllListeners();
            lbGlobalTabBtn.onClick.AddListener(() =>
            {
                lbShowWeekly = false;
                UpdateLeaderboardTabs();
                RenderLeaderboard();
            });
        }
        if (lbWeeklyTabBtn != null)
        {
            lbWeeklyTabBtn.onClick.RemoveAllListeners();
            lbWeeklyTabBtn.onClick.AddListener(() =>
            {
                lbShowWeekly = true;
                UpdateLeaderboardTabs();
                RenderLeaderboard();
            });
        }

        // Shop buttons
        if (shopCloseBtn != null)
        {
            shopCloseBtn.onClick.RemoveAllListeners();
            shopCloseBtn.onClick.AddListener(() => { if (shopModal != null) shopModal.SetActive(false); });
        }
        if (shopCharTabBtn != null)
        {
            shopCharTabBtn.onClick.RemoveAllListeners();
            shopCharTabBtn.onClick.AddListener(() =>
            {
                shopShowWeapons = false;
                UpdateShopTabs();
            });
        }
        if (shopWeaponTabBtn != null)
        {
            shopWeaponTabBtn.onClick.RemoveAllListeners();
            shopWeaponTabBtn.onClick.AddListener(() =>
            {
                shopShowWeapons = true;
                UpdateShopTabs();
            });
        }

        // Quests buttons
        if (questCloseBtn != null)
        {
            questCloseBtn.onClick.RemoveAllListeners();
            questCloseBtn.onClick.AddListener(() => { if (questModal != null) questModal.SetActive(false); });
        }
        if (questCheckInTabBtn != null)
        {
            questCheckInTabBtn.onClick.RemoveAllListeners();
            questCheckInTabBtn.onClick.AddListener(() =>
            {
                questShowDaily = false;
                UpdateQuestTabs();
            });
        }
        if (questDailyTabBtn != null)
        {
            questDailyTabBtn.onClick.RemoveAllListeners();
            questDailyTabBtn.onClick.AddListener(() =>
            {
                questShowDaily = true;
                UpdateQuestTabs();
            });
        }
        if (checkInActionBtn != null)
        {
            checkInActionBtn.onClick.RemoveAllListeners();
            checkInActionBtn.onClick.AddListener(DoCheckInAsync);
        }
    }

    private void HandleProfileUpdated()
    {
        UpdateGoldLabels();
        UpdateSelectedHeroCard();
        if (shopModal != null && shopModal.activeSelf && cachedCatalog != null)
        {
            RenderShopCharacters();
            RenderShopWeapons();
        }
    }

    private void RefreshDynamicData()
    {
        UpdateEventBanner();
        UpdateGoldLabels();
        UpdateSelectedHeroCard();
        FetchQuestsBadgeAsync();
    }

    private void UpdateSelectedHeroCard()
    {
        int idx = DataGame.Instance != null ? Mathf.Clamp(DataGame.Instance.SelectedCharacterIndex, 0, HeroNames.Length - 1) : 0;
        if (selectedHeroPortrait != null)
        {
            Sprite soldierSp = LoadSprite("UI/soldier_avatar");
            if (soldierSp != null) selectedHeroPortrait.sprite = soldierSp;
            selectedHeroPortrait.preserveAspect = true;
        }
        if (selectedLoadoutBadge != null)
        {
            if (idx > 0)
            {
                Sprite badgeSp = LoadSprite($"ShopIcons/char_{idx}");
                if (badgeSp != null) selectedLoadoutBadge.sprite = badgeSp;
                selectedLoadoutBadge.preserveAspect = true;
                selectedLoadoutBadge.gameObject.SetActive(badgeSp != null);
            }
            else
            {
                selectedLoadoutBadge.gameObject.SetActive(false);
            }
        }
        if (selectedHeroNameText != null)
            selectedHeroNameText.text = HeroNames[idx];
        if (selectedHeroPerkText != null)
            selectedHeroPerkText.text = HeroPerks[idx];
    }

    private void UpdateEventBanner()
    {
        if (eventBannerObj == null || eventBannerText == null) return;
        string banner = "";
        float goldMult = 1f;
        bool isLoaded = false;
        if (RemoteConfigManager.Instance != null && RemoteConfigManager.Instance.Config != null)
        {
            banner = RemoteConfigManager.Instance.Config.eventBannerText;
            goldMult = RemoteConfigManager.Instance.Config.goldMultiplier;
            isLoaded = RemoteConfigManager.Instance.IsLoaded;
        }

        if (string.IsNullOrWhiteSpace(banner))
        {
            eventBannerObj.SetActive(false);
        }
        else
        {
            eventBannerText.text = banner;
            eventBannerText.textWrappingMode = TextWrappingModes.NoWrap;
            eventBannerObj.SetActive(true);
        }

        if (eventMultiplierObj != null && eventMultiplierText != null)
        {
            if (Mathf.Abs(goldMult - 1f) > 0.01f)
            {
                eventMultiplierObj.SetActive(true);
                eventMultiplierText.text = $"VÀNG x{goldMult:0.#}";
            }
            else if (isLoaded)
            {
                eventMultiplierObj.SetActive(true);
                eventMultiplierText.text = "SỰ KIỆN";
            }
            else
            {
                eventMultiplierObj.SetActive(false);
            }
        }
    }

    private void PlayUISound(AudioClip clip)
    {
        if (clip != null && uiAudioSource != null)
            uiAudioSource.PlayOneShot(clip);
    }

    // ──────────────────────────────────────────────
    // MODAL 1: LEADERBOARD
    // ──────────────────────────────────────────────

    public void OpenLeaderboardModal()
    {
        if (shopModal != null) shopModal.SetActive(false);
        if (questModal != null) questModal.SetActive(false);
        if (lbModal != null) lbModal.SetActive(true);
        UpdateLeaderboardTabs();
        FetchLeaderboardAsync();
    }

    private void UpdateLeaderboardTabs()
    {
        SetTabVisual(lbGlobalTabBtn, !lbShowWeekly, ColGold);
        SetTabVisual(lbWeeklyTabBtn, lbShowWeekly, ColBlue);
        if (lbPrizeBanner != null) lbPrizeBanner.gameObject.SetActive(lbShowWeekly);
    }

    private async void FetchLeaderboardAsync()
    {
        if (lbStatusText != null) lbStatusText.text = "Đang tải bảng xếp hạng...";
        var result = await AwsApiClient.GetAsync<LeaderboardResponse>("/leaderboard", requiresAuth: true);
        if (result.Success && result.Data != null)
        {
            cachedLeaderboard = result.Data;
            if (lbStatusText != null)
                lbStatusText.text = lbShowWeekly ? "Bảng xếp hạng đua Top tuần này" : $"Cập nhật thành công ({result.Data.topPlayers?.Length ?? 0} chiến binh)";
            RenderLeaderboard();
        }
        else
        {
            if (lbStatusText != null)
                lbStatusText.text = $"<color=#FF6666>{result.ErrorMessage}</color>";
        }
    }

    private void RenderLeaderboard()
    {
        ClearChildren(lbListContent);
        if (cachedLeaderboard == null) return;

        LeaderboardEntryDto[] entries = lbShowWeekly
            ? cachedLeaderboard.weeklyTopPlayers
            : cachedLeaderboard.topPlayers;

        string myUid = AwsAuthManager.Instance != null ? AwsAuthManager.Instance.CurrentUserId : "";

        if (entries == null || entries.Length == 0)
        {
            GameObject empty = CreateSlicedBox("Empty", lbListContent, ColCardAlt);
            empty.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 88f);
            empty.AddComponent<LayoutElement>().preferredHeight = 88f;
            TextMeshProUGUI et = CreateText("Text", empty.transform, "Chưa có dữ liệu bảng xếp hạng. Hãy chơi 1 trận để ghi danh!", 22, ColMuted, TextAlignmentOptions.Center, FontStyles.Normal);
            Stretch(et.rectTransform, 14f, 6f, 14f, 6f);
        }
        else
        {
            for (int i = 0; i < entries.Length; i++)
            {
                LeaderboardEntryDto e = entries[i];
                bool isMe = !string.IsNullOrEmpty(myUid) && e.userId == myUid;
                Color rowBg = isMe ? ColHighlight : (i % 2 == 0 ? ColCard : ColCardAlt);

                GameObject row = CreateSlicedBox($"Row_{i}", lbListContent, rowBg);
                row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 56f);
                row.AddComponent<LayoutElement>().preferredHeight = 56f;
                if (isMe || i < 3)
                {
                    Color outline = i == 0 ? ColGold : (i == 1 ? ColSilver : (i == 2 ? ColBronze : ColGold));
                    AddOutline(row, outline, isMe ? 2.2f : 1.2f);
                }

                Color rankCol = i == 0 ? ColGold : (i == 1 ? ColSilver : (i == 2 ? ColBronze : Color.white));
                BuildLeaderboardRowCells(
                    row.transform,
                    $"#{e.rank}",
                    isMe ? $"{e.username} (Bạn)" : e.username,
                    e.zombiesKilled.ToString(),
                    $"{e.survivalSeconds}s",
                    $"Lv.{e.level}",
                    e.score.ToString("N0"),
                    rankCol,
                    false
                );
            }
        }

        if (lbMyRankText != null)
        {
            if (cachedLeaderboard.myEntry != null && cachedLeaderboard.myRank > 0)
            {
                var me = cachedLeaderboard.myEntry;
                lbMyRankText.text = $"Hạng của bạn: <color=#F5B82E>#{cachedLeaderboard.myRank}</color>   |   Điểm cao nhất: <color=#F5B82E>{me.score:N0}</color>   |   Hạ gục: {me.zombiesKilled}   |   Màn: Lv.{me.level}";
            }
            else
            {
                lbMyRankText.text = "Bạn chưa có điểm trên bảng xếp hạng — Hãy vào chơi 1 màn để ghi danh!";
            }
        }
    }

    private void BuildLeaderboardRowCells(Transform parent, string rank, string name, string kills, string time, string level, string score, Color rankCol, bool bold)
    {
        FontStyles st = bold ? FontStyles.Bold : FontStyles.Normal;
        float[] widths = { 0.10f, 0.36f, 0.12f, 0.14f, 0.11f, 0.17f };
        string[] vals = { rank, name, kills, time, level, score };
        TextAlignmentOptions[] aligns = {
            TextAlignmentOptions.Center, TextAlignmentOptions.Left,
            TextAlignmentOptions.Center, TextAlignmentOptions.Center,
            TextAlignmentOptions.Center, TextAlignmentOptions.Right
        };

        float x = 0f;
        for (int i = 0; i < widths.Length; i++)
        {
            Color col = (i == 0 || i == 5) ? rankCol : Color.white;
            TextMeshProUGUI t = CreateText($"Col_{i}", parent, vals[i], bold ? 19 : 21, col, aligns[i], (i == 0 || i == 5) ? FontStyles.Bold : st);
            t.rectTransform.anchorMin = new Vector2(x, 0f);
            t.rectTransform.anchorMax = new Vector2(x + widths[i], 1f);
            t.rectTransform.offsetMin = new Vector2(14f, 2f);
            t.rectTransform.offsetMax = new Vector2(-14f, -2f);
            t.overflowMode = TextOverflowModes.Ellipsis;
            x += widths[i];
        }
    }

    // ──────────────────────────────────────────────
    // MODAL 2: SHOP (9 CHARACTERS + 3 WEAPONS)
    // ──────────────────────────────────────────────

    public void OpenShopModal()
    {
        if (lbModal != null) lbModal.SetActive(false);
        if (questModal != null) questModal.SetActive(false);
        if (shopModal != null) shopModal.SetActive(true);
        UpdateGoldLabels();
        UpdateShopTabs();
        FetchShopCatalogAsync();
    }

    private void UpdateShopTabs()
    {
        SetTabVisual(shopCharTabBtn, !shopShowWeapons, ColBlue);
        SetTabVisual(shopWeaponTabBtn, shopShowWeapons, ColGold);
        if (shopCharScroll != null) shopCharScroll.SetActive(!shopShowWeapons);
        if (shopWeaponScroll != null) shopWeaponScroll.SetActive(shopShowWeapons);
    }

    private async void FetchShopCatalogAsync()
    {
        if (shopStatusText != null) shopStatusText.text = "Đang tải danh mục cửa hàng...";
        var result = await AwsApiClient.GetAsync<ShopCatalogResponse>("/shop/catalog", requiresAuth: true);
        if (result.Success && result.Data != null)
        {
            cachedCatalog = result.Data;
            if (shopStatusText != null) shopStatusText.text = "";
            RenderShopCharacters();
            RenderShopWeapons();
        }
        else
        {
            if (shopStatusText != null) shopStatusText.text = $"<color=#FF6666>{result.ErrorMessage}</color>";
        }
    }

    private void RenderShopCharacters()
    {
        ClearChildren(shopCharGrid);
        if (cachedCatalog?.characters == null) return;

        DataGame dg = DataGame.Instance;
        int gold = dg != null ? dg.Gold : 0;
        int selected = dg != null ? dg.SelectedCharacterIndex : 0;

        foreach (var ch in cachedCatalog.characters)
        {
            bool unlocked = dg != null && dg.IsCharacterUnlocked(ch.index);
            bool isSelected = selected == ch.index;

            GameObject card = CreateSlicedBox($"Char_{ch.index}", shopCharGrid, isSelected ? ColHighlight : ColCard);
            AddOutline(card, isSelected ? ColEmerald : (unlocked ? ColBlue : ColBorder), isSelected ? 2.5f : 1.5f);

            // Portrait
            Sprite portrait = LoadSprite($"ShopIcons/char_{ch.index}");
            GameObject portBg = CreateSlicedBox("PortraitBg", card.transform, new Color(0.08f, 0.10f, 0.13f, 1f));
            RectTransform pbgRt = portBg.GetComponent<RectTransform>();
            pbgRt.anchorMin = new Vector2(0f, 1f);
            pbgRt.anchorMax = new Vector2(0f, 1f);
            pbgRt.pivot = new Vector2(0f, 1f);
            pbgRt.anchoredPosition = new Vector2(12f, -12f);
            pbgRt.sizeDelta = new Vector2(92f, 92f);
            AddOutline(portBg, isSelected ? ColEmerald : ColBorder, 1.5f);

            if (portrait != null)
            {
                GameObject imgObj = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
                imgObj.transform.SetParent(portBg.transform, false);
                Image img = imgObj.GetComponent<Image>();
                img.sprite = portrait;
                img.preserveAspect = true;
                Stretch(img.rectTransform, 6f, 6f, 6f, 6f);
            }

            // Name & Perk
            TextMeshProUGUI nameTxt = CreateText("Name", card.transform, ch.name, 23, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
            nameTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            nameTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            nameTxt.rectTransform.pivot = new Vector2(0f, 1f);
            nameTxt.rectTransform.anchoredPosition = new Vector2(118f, -14f);
            nameTxt.rectTransform.sizeDelta = new Vector2(-130f, 32f);

            TextMeshProUGUI perkTxt = CreateText("Perk", card.transform, ch.perk, 18, ColGold, TextAlignmentOptions.TopLeft, FontStyles.Normal);
            perkTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            perkTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            perkTxt.rectTransform.pivot = new Vector2(0f, 1f);
            perkTxt.rectTransform.anchoredPosition = new Vector2(118f, -48f);
            perkTxt.rectTransform.sizeDelta = new Vector2(-130f, 58f);

            // Button
            string btnLabel;
            Color btnColor;
            bool interactable = true;
            if (isSelected)
            {
                btnLabel = "ĐANG DÙNG";
                btnColor = ColEmerald;
                interactable = false;
            }
            else if (unlocked)
            {
                btnLabel = "TRANG BỊ";
                btnColor = ColBlue;
            }
            else
            {
                btnLabel = $"MUA  •  {ch.price:N0} VÀNG";
                btnColor = gold >= ch.price ? ColGoldBtn : ColDisabledBtn;
                interactable = gold >= ch.price;
            }

            int capturedIdx = ch.index;
            Button actionBtn = CreateActionButton("ActionBtn", card.transform, btnLabel, btnColor, Vector2.zero, () =>
            {
                if (unlocked) SelectCharacterAsync(capturedIdx);
                else BuyCharacterAsync(capturedIdx);
            });
            actionBtn.interactable = interactable;
            RectTransform bRt = actionBtn.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 0f);
            bRt.anchorMax = new Vector2(1f, 0f);
            bRt.pivot = new Vector2(0.5f, 0f);
            bRt.anchoredPosition = new Vector2(0f, 10f);
            bRt.sizeDelta = new Vector2(-24f, 46f);
        }
    }

    private void RenderShopWeapons()
    {
        ClearChildren(shopWeaponList);
        if (cachedCatalog?.weapons == null) return;

        DataGame dg = DataGame.Instance;
        int gold = dg != null ? dg.Gold : 0;

        foreach (var w in cachedCatalog.weapons)
        {
            int level = dg != null ? dg.GetWeaponLevel(w.id) : 1;
            int cost = w.baseUpgradeCost * level;
            bool isMax = level >= w.maxLevel;
            int bonusDmg = (level - 1) * 12;
            int bonusSpd = (level - 1) * 4;
            int bonusAmmo = (level - 1) * 10;

            GameObject card = CreateSlicedBox($"Weapon_{w.id}", shopWeaponList, ColCard);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 180f);
            card.AddComponent<LayoutElement>().preferredHeight = 172f;
            AddOutline(card, isMax ? ColEmerald : ColGold, 1.8f);

            // Weapon icon
            GameObject iconBg = CreateSlicedBox("IconBg", card.transform, new Color(0.08f, 0.10f, 0.13f, 1f));
            RectTransform ibRt = iconBg.GetComponent<RectTransform>();
            ibRt.anchorMin = new Vector2(0f, 0.5f);
            ibRt.anchorMax = new Vector2(0f, 0.5f);
            ibRt.pivot = new Vector2(0f, 0.5f);
            ibRt.anchoredPosition = new Vector2(22f, 0f);
            ibRt.sizeDelta = new Vector2(168f, 120f);
            AddOutline(iconBg, ColBorder, 1.5f);

            Sprite wSp = LoadSprite($"ShopIcons/weapon_{w.id}");
            if (wSp != null)
            {
                GameObject imgObj = new GameObject("Sprite", typeof(RectTransform), typeof(Image));
                imgObj.transform.SetParent(iconBg.transform, false);
                Image img = imgObj.GetComponent<Image>();
                img.sprite = wSp;
                img.preserveAspect = true;
                Stretch(img.rectTransform, 10f, 10f, 10f, 10f);
            }

            // Info
            TextMeshProUGUI titleTxt = CreateText("Title", card.transform, $"{w.name}   <color=#F5B82E>Lv.{level}/{w.maxLevel}</color>", 26, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTxt.rectTransform.pivot = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchoredPosition = new Vector2(214f, -24f);
            titleTxt.rectTransform.sizeDelta = new Vector2(-500f, 38f);

            TextMeshProUGUI descTxt = CreateText("Desc", card.transform, w.description, 19, ColMuted, TextAlignmentOptions.Left, FontStyles.Normal);
            descTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            descTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            descTxt.rectTransform.pivot = new Vector2(0f, 1f);
            descTxt.rectTransform.anchoredPosition = new Vector2(214f, -68f);
            descTxt.rectTransform.sizeDelta = new Vector2(-500f, 32f);

            TextMeshProUGUI bonusTxt = CreateText("Bonus", card.transform,
                $"Hiệu ứng hiện tại:  <color=#38D67A>DMG +{bonusDmg}%</color>  •  <color=#5CC2FF>Tốc bắn +{bonusSpd}%</color>  •  <color=#F5B82E>Đạn +{bonusAmmo}%</color>",
                20, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
            bonusTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            bonusTxt.rectTransform.anchorMax = new Vector2(1f, 0f);
            bonusTxt.rectTransform.pivot = new Vector2(0f, 0f);
            bonusTxt.rectTransform.anchoredPosition = new Vector2(214f, 26f);
            bonusTxt.rectTransform.sizeDelta = new Vector2(-500f, 36f);

            string btnLabel = isMax ? "ĐÃ TỐI ĐA" : $"NÂNG CẤP\n{cost:N0} VÀNG";
            Color btnCol = isMax ? ColEmerald : (gold >= cost ? ColGoldBtn : ColDisabledBtn);
            string capturedId = w.id;
            Button upBtn = CreateActionButton("UpgradeBtn", card.transform, btnLabel, btnCol, new Vector2(250f, 88f), () => UpgradeWeaponAsync(capturedId));
            upBtn.interactable = !isMax && gold >= cost;
            AnchorRight(upBtn.GetComponent<RectTransform>(), -24f, 0f);
        }
    }

    private async void BuyCharacterAsync(int characterIndex)
    {
        if (shopBusy) return;
        shopBusy = true;
        if (shopStatusText != null) shopStatusText.text = "Đang mở khóa chuyên môn...";
        try
        {
            var res = await AwsApiClient.PostAsync<ProfileResponse>("/shop/buy-character", new BuyCharacterRequest { characterIndex = characterIndex }, requiresAuth: true);
            if (res.Success && res.Data != null && res.Data.profile != null)
            {
                DataGame.Instance?.ApplyProfileDto(res.Data.profile);
                if (shopStatusText != null) shopStatusText.text = "<color=#38D67A>Đã mở khóa & trang bị chuyên môn thành công!</color>";
                PlayUISound(successSound);
                ReportUpgradeQuestProgress();
            }
            else if (shopStatusText != null)
            {
                shopStatusText.text = $"<color=#FF6666>{res.ErrorMessage}</color>";
                PlayUISound(errorSound);
            }
        }
        finally
        {
            shopBusy = false;
        }
    }

    private async void SelectCharacterAsync(int characterIndex)
    {
        if (shopBusy) return;
        shopBusy = true;
        if (shopStatusText != null) shopStatusText.text = "Đang đổi chuyên môn...";
        try
        {
            var res = await AwsApiClient.PostAsync<ProfileResponse>("/shop/select-character", new SelectCharacterRequest { characterIndex = characterIndex }, requiresAuth: true);
            if (res.Success && res.Data != null && res.Data.profile != null)
            {
                DataGame.Instance?.ApplyProfileDto(res.Data.profile);
                if (shopStatusText != null) shopStatusText.text = "<color=#38D67A>Đã trang bị chuyên môn!</color>";
                PlayUISound(successSound);
            }
            else if (shopStatusText != null)
            {
                shopStatusText.text = $"<color=#FF6666>{res.ErrorMessage}</color>";
                PlayUISound(errorSound);
            }
        }
        finally
        {
            shopBusy = false;
        }
    }

    private async void UpgradeWeaponAsync(string weaponId)
    {
        if (shopBusy) return;
        shopBusy = true;
        if (shopStatusText != null) shopStatusText.text = "Đang nâng cấp vũ khí...";
        try
        {
            var res = await AwsApiClient.PostAsync<ProfileResponse>("/shop/upgrade-weapon", new UpgradeWeaponRequest { weaponId = weaponId }, requiresAuth: true);
            if (res.Success && res.Data != null && res.Data.profile != null)
            {
                DataGame.Instance?.ApplyProfileDto(res.Data.profile);
                if (shopStatusText != null) shopStatusText.text = "<color=#38D67A>Nâng cấp vũ khí thành công!</color>";
                PlayUISound(successSound);
                ReportUpgradeQuestProgress();
            }
            else if (shopStatusText != null)
            {
                shopStatusText.text = $"<color=#FF6666>{res.ErrorMessage}</color>";
                PlayUISound(errorSound);
            }
        }
        finally
        {
            shopBusy = false;
        }
    }

    private async void ReportUpgradeQuestProgress()
    {
        var qRes = await AwsApiClient.PostAsync<QuestProgressResponse>(
            "/quests/progress",
            new QuestProgressRequest { killsDelta = 0, winsDelta = 0, upgradesDelta = 1 },
            requiresAuth: true
        );
        if (qRes.Success && qRes.Data != null && qRes.Data.questsState != null)
        {
            cachedQuests = qRes.Data.questsState;
            UpdateBadgeDot();
        }
    }

    // ──────────────────────────────────────────────
    // MODAL 3: DAILY QUESTS & 7-DAY CHECK-IN
    // ──────────────────────────────────────────────

    public void OpenQuestsModal()
    {
        if (lbModal != null) lbModal.SetActive(false);
        if (shopModal != null) shopModal.SetActive(false);
        if (questModal != null) questModal.SetActive(true);
        UpdateGoldLabels();
        UpdateQuestTabs();
        FetchQuestsAsync();
    }

    private void UpdateQuestTabs()
    {
        SetTabVisual(questCheckInTabBtn, !questShowDaily, ColGold);
        SetTabVisual(questDailyTabBtn, questShowDaily, ColEmerald);
        if (checkInSection != null) checkInSection.SetActive(!questShowDaily);
        if (dailyQuestSection != null) dailyQuestSection.SetActive(questShowDaily);
    }

    private async void FetchQuestsBadgeAsync()
    {
        if (AwsAuthManager.Instance == null || !AwsAuthManager.Instance.IsLoggedIn) return;
        var res = await AwsApiClient.GetAsync<QuestsStateDto>("/quests", requiresAuth: true);
        if (res.Success && res.Data != null)
        {
            cachedQuests = res.Data;
            UpdateBadgeDot();
        }
    }

    private async void FetchQuestsAsync()
    {
        if (questStatusText != null) questStatusText.text = "Đang tải nhiệm vụ & điểm danh...";
        var res = await AwsApiClient.GetAsync<QuestsStateDto>("/quests", requiresAuth: true);
        if (res.Success && res.Data != null)
        {
            cachedQuests = res.Data;
            if (questStatusText != null) questStatusText.text = $"Ngày: {res.Data.dailyDate}  •  Chuỗi điểm danh: {res.Data.checkInStreak}/7 ngày";
            UpdateBadgeDot();
            RenderCheckIn();
            RenderDailyQuests();
        }
        else if (questStatusText != null)
        {
            questStatusText.text = $"<color=#FF6666>{res.ErrorMessage}</color>";
        }
    }

    private void UpdateBadgeDot()
    {
        if (questBadgeDot != null)
            questBadgeDot.SetActive(cachedQuests != null && cachedQuests.hasClaimableReward);
    }

    private void RenderCheckIn()
    {
        ClearChildren(checkInGrid);
        if (cachedQuests == null || cachedQuests.checkInRewards == null) return;

        Sprite giftSp = LoadSprite("UI/icon_gift");
        int streak = cachedQuests.checkInStreak;
        bool checkedIn = cachedQuests.checkedInToday;
        int nextDay = cachedQuests.nextCheckInDay;

        for (int i = 0; i < cachedQuests.checkInRewards.Length; i++)
        {
            int day = i + 1;
            int reward = cachedQuests.checkInRewards[i];
            bool claimed = day <= streak && !(streak >= 7 && !checkedIn);
            bool isToday = !checkedIn && day == nextDay;

            Color bg = claimed ? new Color(0.11f, 0.22f, 0.16f, 1f) : (isToday ? ColHighlight : ColCard);
            Color outline = claimed ? ColEmerald : (isToday ? ColGold : ColBorder);

            GameObject tile = CreateSlicedBox($"Day_{day}", checkInGrid, bg);
            AddOutline(tile, outline, isToday ? 3f : 1.5f);

            TextMeshProUGUI dayTxt = CreateText("DayLabel", tile.transform, $"NGÀY {day}", 20, isToday ? ColGold : Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            dayTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            dayTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            dayTxt.rectTransform.pivot = new Vector2(0.5f, 1f);
            dayTxt.rectTransform.anchoredPosition = new Vector2(0f, -12f);
            dayTxt.rectTransform.sizeDelta = new Vector2(-12f, 28f);

            if (giftSp != null)
            {
                GameObject iconObj = new GameObject("Gift", typeof(RectTransform), typeof(Image));
                iconObj.transform.SetParent(tile.transform, false);
                Image img = iconObj.GetComponent<Image>();
                img.sprite = giftSp;
                img.preserveAspect = true;
                img.color = claimed ? new Color(1f, 1f, 1f, 0.45f) : Color.white;
                RectTransform irt = iconObj.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.5f, 0.5f);
                irt.anchorMax = new Vector2(0.5f, 0.5f);
                irt.anchoredPosition = new Vector2(0f, 2f);
                irt.sizeDelta = new Vector2(76f, 76f);
            }

            string bottomLabel = claimed ? "<color=#38D67A>ĐÃ NHẬN</color>" : $"+{reward:N0} VÀNG";
            TextMeshProUGUI rTxt = CreateText("Reward", tile.transform, bottomLabel, 20, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
            rTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            rTxt.rectTransform.anchorMax = new Vector2(1f, 0f);
            rTxt.rectTransform.pivot = new Vector2(0.5f, 0f);
            rTxt.rectTransform.anchoredPosition = new Vector2(0f, 12f);
            rTxt.rectTransform.sizeDelta = new Vector2(-12f, 30f);
        }

        if (checkInActionBtn != null)
        {
            checkInActionBtn.interactable = !checkedIn;
            checkInActionBtn.GetComponent<Image>().color = checkedIn ? ColDisabledBtn : ColEmerald;
            if (checkInActionLabel != null)
                checkInActionLabel.text = checkedIn ? "ĐÃ ĐIỂM DANH HÔM NAY" : $"ĐIỂM DANH NGÀY {nextDay}";
        }
    }

    private void RenderDailyQuests()
    {
        ClearChildren(dailyQuestList);
        if (cachedQuests?.quests == null) return;

        Sprite coinSp = LoadSprite("UI/icon_gold_coin");

        foreach (var q in cachedQuests.quests)
        {
            GameObject card = CreateSlicedBox($"Quest_{q.id}", dailyQuestList, q.claimed ? ColCardAlt : ColCard);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 152f);
            card.AddComponent<LayoutElement>().preferredHeight = 148f;
            AddOutline(card, q.canClaim ? ColEmerald : (q.claimed ? ColBorder : ColBlue), q.canClaim ? 2.5f : 1.5f);

            TextMeshProUGUI titleTxt = CreateText("Title", card.transform, q.title, 25, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTxt.rectTransform.pivot = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchoredPosition = new Vector2(26f, -20f);
            titleTxt.rectTransform.sizeDelta = new Vector2(-340f, 38f);

            // Progress bar
            GameObject barBg = CreateSlicedBox("BarBg", card.transform, new Color(0.08f, 0.10f, 0.13f, 1f), "UI/ui_bar_frame");
            RectTransform barBgRt = barBg.GetComponent<RectTransform>();
            barBgRt.anchorMin = new Vector2(0f, 0f);
            barBgRt.anchorMax = new Vector2(1f, 0f);
            barBgRt.pivot = new Vector2(0f, 0f);
            barBgRt.anchoredPosition = new Vector2(26f, 28f);
            barBgRt.sizeDelta = new Vector2(-360f, 32f);
            AddOutline(barBg, ColBorder, 1.2f);

            float fill = q.target > 0 ? Mathf.Clamp01((float)q.progress / q.target) : 0f;
            GameObject barFill = CreateSlicedBox("BarFill", barBg.transform, q.progress >= q.target ? ColEmerald : ColBlue, "UI/ui_bar_frame");
            RectTransform bfRt = barFill.GetComponent<RectTransform>();
            bfRt.anchorMin = Vector2.zero;
            bfRt.anchorMax = new Vector2(fill, 1f);
            bfRt.offsetMin = Vector2.zero;
            bfRt.offsetMax = Vector2.zero;

            TextMeshProUGUI pTxt = CreateText("ProgressText", barBg.transform, $"{q.progress} / {q.target}", 18, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(pTxt.rectTransform, 6f, 0f, 6f, 0f);

            // Reward badge + Claim button
            if (coinSp != null)
            {
                GameObject cObj = new GameObject("Coin", typeof(RectTransform), typeof(Image));
                cObj.transform.SetParent(card.transform, false);
                Image cImg = cObj.GetComponent<Image>();
                cImg.sprite = coinSp;
                cImg.preserveAspect = true;
                RectTransform cRt = cObj.GetComponent<RectTransform>();
                cRt.anchorMin = new Vector2(1f, 0.5f);
                cRt.anchorMax = new Vector2(1f, 0.5f);
                cRt.pivot = new Vector2(1f, 0.5f);
                cRt.anchoredPosition = new Vector2(-246f, 28f);
                cRt.sizeDelta = new Vector2(34f, 34f);
            }

            TextMeshProUGUI rTxt = CreateText("RewardTxt", card.transform, $"+{q.rewardGold} Vàng", 21, ColGold, TextAlignmentOptions.Right, FontStyles.Bold);
            rTxt.rectTransform.anchorMin = new Vector2(1f, 0.5f);
            rTxt.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            rTxt.rectTransform.pivot = new Vector2(1f, 0.5f);
            rTxt.rectTransform.anchoredPosition = new Vector2(-28f, 28f);
            rTxt.rectTransform.sizeDelta = new Vector2(210f, 34f);

            string btnLabel = q.claimed ? "ĐÃ NHẬN" : (q.canClaim ? "NHẬN THƯỞNG" : "ĐANG LÀM");
            Color btnCol = q.claimed ? ColDisabledBtn : (q.canClaim ? ColEmerald : ColDisabledBtn);
            string capturedId = q.id;
            Button claimBtn = CreateActionButton("ClaimBtn", card.transform, btnLabel, btnCol, new Vector2(246f, 52f), () => ClaimQuestAsync(capturedId));
            claimBtn.interactable = q.canClaim;
            RectTransform clRt = claimBtn.GetComponent<RectTransform>();
            clRt.anchorMin = new Vector2(1f, 0.5f);
            clRt.anchorMax = new Vector2(1f, 0.5f);
            clRt.pivot = new Vector2(1f, 0.5f);
            clRt.anchoredPosition = new Vector2(-26f, -24f);
        }
    }

    private async void DoCheckInAsync()
    {
        if (questBusy) return;
        questBusy = true;
        if (questStatusText != null) questStatusText.text = "Đang điểm danh...";
        try
        {
            var res = await AwsApiClient.PostAsync<QuestRewardResponse>("/quests/checkin", new object(), requiresAuth: true);
            if (res.Success && res.Data != null)
            {
                if (res.Data.profile != null) DataGame.Instance?.ApplyProfileDto(res.Data.profile);
                if (res.Data.questsState != null) cachedQuests = res.Data.questsState;
                if (questStatusText != null) questStatusText.text = $"<color=#38D67A>Điểm danh thành công! Nhận +{res.Data.rewardGold:N0} Vàng!</color>";
                PlayUISound(successSound);
                UpdateBadgeDot();
                RenderCheckIn();
            }
            else if (questStatusText != null)
            {
                questStatusText.text = $"<color=#FF6666>{res.ErrorMessage}</color>";
                PlayUISound(errorSound);
            }
        }
        finally
        {
            questBusy = false;
        }
    }

    private async void ClaimQuestAsync(string questId)
    {
        if (questBusy) return;
        questBusy = true;
        if (questStatusText != null) questStatusText.text = "Đang nhận thưởng...";
        try
        {
            var res = await AwsApiClient.PostAsync<QuestRewardResponse>("/quests/claim", new QuestClaimRequest { questId = questId }, requiresAuth: true);
            if (res.Success && res.Data != null)
            {
                if (res.Data.profile != null) DataGame.Instance?.ApplyProfileDto(res.Data.profile);
                if (res.Data.questsState != null) cachedQuests = res.Data.questsState;
                if (questStatusText != null) questStatusText.text = $"<color=#38D67A>Nhận thưởng thành công! +{res.Data.rewardGold:N0} Vàng!</color>";
                PlayUISound(successSound);
                UpdateBadgeDot();
                RenderDailyQuests();
            }
            else if (questStatusText != null)
            {
                questStatusText.text = $"<color=#FF6666>{res.ErrorMessage}</color>";
                PlayUISound(errorSound);
            }
        }
        finally
        {
            questBusy = false;
        }
    }

    private void UpdateGoldLabels()
    {
        string goldStr = (DataGame.Instance != null ? DataGame.Instance.Gold : 0).ToString("N0");
        if (shopGoldText != null) shopGoldText.text = goldStr;
        if (questGoldText != null) questGoldText.text = goldStr;
    }

    // ──────────────────────────────────────────────
    // RUNTIME ROW HELPERS
    // ──────────────────────────────────────────────

    private Button CreateActionButton(string name, Transform parent, string label, Color bgColor, Vector2 size, Action onClick)
    {
        GameObject obj = CreateSlicedBox(name, parent, bgColor, "UI/ui_btn_frame");
        if (size != Vector2.zero)
            obj.GetComponent<RectTransform>().sizeDelta = size;

        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = obj.GetComponent<Image>();
        btn.onClick.AddListener(() =>
        {
            PlayUISound(clickSound);
            onClick?.Invoke();
        });

        TextMeshProUGUI txt = CreateText("Label", obj.transform, label, 20, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 8f, 4f, 8f, 4f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 13;
        txt.fontSizeMax = 21;
        Shadow sh = txt.gameObject.AddComponent<Shadow>();
        sh.effectColor = new Color(0f, 0f, 0f, 0.75f);
        sh.effectDistance = new Vector2(1.5f, -1.5f);
        return btn;
    }

    private GameObject CreateSlicedBox(string name, Transform parent, Color color, string spritePath = "UI/ui_card_frame")
    {
        GameObject obj = CreateBox(name, parent, color);
        Sprite sp = LoadSprite(spritePath);
        if (sp != null)
        {
            Image img = obj.GetComponent<Image>();
            img.sprite = sp;
            img.type = Image.Type.Sliced;
        }
        return obj;
    }

    private void SetTabVisual(Button btn, bool active, Color activeColor)
    {
        if (btn == null) return;
        Image img = btn.GetComponent<Image>();
        TextMeshProUGUI txt = btn.GetComponentInChildren<TextMeshProUGUI>();
        Color resolvedActive = (activeColor == ColGold) ? ColGoldBtn : activeColor;
        if (img != null) img.color = active ? resolvedActive : ColCard;
        if (txt != null) txt.color = active ? Color.white : ColMuted;
    }

    private GameObject CreateBox(string name, Transform parent, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.layer = 5;
        obj.transform.SetParent(parent, false);
        obj.GetComponent<Image>().color = color;
        return obj;
    }

    private TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize, Color color, TextAlignmentOptions align, FontStyles style)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.layer = 5;
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (uiFont != null) tmp.font = uiFont;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = align;
        tmp.fontStyle = style;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void AddOutline(GameObject obj, Color color, float thickness)
    {
        Outline outline = obj.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(thickness, -thickness);
    }

    private static void Stretch(RectTransform rt, float left, float bottom, float right, float top)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
    }

    private static void AnchorRight(RectTransform rt, float offsetX, float offsetY)
    {
        rt.anchorMin = new Vector2(1f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.pivot = new Vector2(1f, 0.5f);
        rt.anchoredPosition = new Vector2(offsetX, offsetY);
    }

    private static void ClearChildren(Transform parent)
    {
        if (parent == null) return;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }

    private Sprite LoadSprite(string resourcePath)
    {
        if (spriteCache.TryGetValue(resourcePath, out Sprite cached) && cached != null)
            return cached;

        Sprite sp = Resources.Load<Sprite>(resourcePath);
        if (sp == null)
        {
            Texture2D tex = Resources.Load<Texture2D>(resourcePath);
            if (tex != null)
            {
                sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }
        }

        if (sp != null) spriteCache[resourcePath] = sp;
        return sp;
    }
}
