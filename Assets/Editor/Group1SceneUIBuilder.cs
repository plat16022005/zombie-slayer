using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Group1SceneUIBuilder
{
    private static readonly Color ColBackdrop    = new Color(0.03f, 0.04f, 0.06f, 0.84f);
    private static readonly Color ColPanel       = new Color(0.09f, 0.11f, 0.15f, 0.98f);
    private static readonly Color ColPanelHeader = new Color(0.13f, 0.16f, 0.21f, 1f);
    private static readonly Color ColCard        = new Color(0.14f, 0.17f, 0.23f, 1f);
    private static readonly Color ColCardAlt     = new Color(0.11f, 0.13f, 0.18f, 1f);
    private static readonly Color ColHighlight   = new Color(0.24f, 0.21f, 0.12f, 1f);
    private static readonly Color ColBorder      = new Color(0.34f, 0.40f, 0.49f, 0.90f);
    private static readonly Color ColGold        = new Color(0.96f, 0.72f, 0.18f, 1f);
    private static readonly Color ColGoldBtn     = new Color(0.84f, 0.54f, 0.07f, 1f);
    private static readonly Color ColSilver      = new Color(0.78f, 0.82f, 0.88f, 1f);
    private static readonly Color ColBronze      = new Color(0.84f, 0.54f, 0.30f, 1f);
    private static readonly Color ColEmerald     = new Color(0.18f, 0.72f, 0.44f, 1f);
    private static readonly Color ColBlue        = new Color(0.22f, 0.52f, 0.84f, 1f);
    private static readonly Color ColDanger      = new Color(0.82f, 0.24f, 0.24f, 1f);
    private static readonly Color ColMuted       = new Color(0.62f, 0.67f, 0.75f, 1f);
    private static readonly Color ColDisabledBtn = new Color(0.24f, 0.27f, 0.32f, 1f);

    private const string CanvasPrefabGuid = "3d4ecf3718f0f9f4298666f37359bb9b";

    // Tactical Loadout catalog matching aws-backend/src/shop.mjs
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
    private static readonly int[] HeroPrices = { 0, 300, 400, 500, 600, 800, 900, 1200, 1500 };

    // Cached sprites/audio for current build run
    private static Sprite spPanel;
    private static Sprite spCard;
    private static Sprite spBtn;
    private static Sprite spBar;
    private static Sprite spCircle;
    private static Sprite spLeaderboard;
    private static Sprite spShop;
    private static Sprite spQuest;
    private static Sprite spCoin;
    private static Sprite spGift;
    private static AudioClip clipClick;
    private static AudioClip clipSuccess;
    private static AudioClip clipError;

    internal static void LoadSharedAssets()
    {
        spPanel       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_panel_frame.png");
        spCard        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_card_frame.png");
        spBtn         = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_btn_frame.png");
        spBar         = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_bar_frame.png");
        spCircle      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_badge_circle.png");
        spLeaderboard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_leaderboard.png");
        spShop        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_shop.png");
        spQuest       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_quest.png");
        spCoin        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_gold_coin.png");
        spGift        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_gift.png");

        clipClick   = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/click.wav");
        clipSuccess = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/notification-confirmation-with-echo-smartsound-fx-lower-tone-2-00-01.mp3");
        clipError   = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/ui-error-negative-mallets-om-fx-1-00-01.mp3");
    }

    // =========================================================================
    // A. MAINMENU GROUP 1 UI BUILDER
    // =========================================================================
    [MenuItem("Tools/Zombie Slayer/Build Group 1 UI in MainMenu")]
    public static void BuildInActiveMainMenuScene()
    {
        MainMenuDarkUIBuilder.BuildDarkMainMenuUI();
    }

    // =========================================================================
    // B. GAMEPLAY CANVAS PREFAB AWS HUD & SUMMARY
    // =========================================================================
    [MenuItem("Tools/Zombie Slayer/Build AWS Gameplay UI in Canvas Prefab")]
    public static void BuildGameplayAwsUIInCanvasPrefab()
    {
        GameplayDarkUIBuilder.BuildDarkGameplayUI();
    }

    private static void UnusedLegacyBuildGameplay()
    {
        ReimportSprites();
        LoadSharedAssets();

        string prefabPath = AssetDatabase.GUIDToAssetPath(CanvasPrefabGuid);
        if (string.IsNullOrEmpty(prefabPath) || !File.Exists(prefabPath))
        {
            prefabPath = "Assets/Prefabs/Cần thiết/Canvas.prefab";
        }
        if (!File.Exists(prefabPath))
        {
            Debug.LogError($"[Group1SceneUIBuilder] Canvas prefab not found! Tried path: {prefabPath}");
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            PlayerUIManager uiMgr = root.GetComponentInChildren<PlayerUIManager>(true);
            TMP_FontAsset font = null;
            if (uiMgr != null)
            {
                SerializedObject soFont = new SerializedObject(uiMgr);
                SerializedProperty propProg = soFont.FindProperty("levelProgressText");
                if (propProg != null && propProg.objectReferenceValue is TextMeshProUGUI tmpProg && tmpProg.font != null)
                    font = tmpProg.font;
            }
            if (font == null)
                font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");

            // Idempotent cleanup
            Transform oldHud = root.transform.Find("MatchStatsHUD");
            if (oldHud != null) Object.DestroyImmediate(oldHud.gameObject);

            Transform victoryPanel = root.transform.Find("PanelVictory");
            Transform defeatPanel  = root.transform.Find("PanelDefeat");
            Transform victoryImg   = victoryPanel != null ? victoryPanel.Find("Image") : null;
            Transform defeatImg    = defeatPanel  != null ? defeatPanel.Find("Image")  : null;

            if (victoryImg != null)
            {
                Transform oldVs = victoryImg.Find("AwsMatchSummary");
                if (oldVs != null) Object.DestroyImmediate(oldVs.gameObject);
            }
            if (defeatImg != null)
            {
                Transform oldDs = defeatImg.Find("AwsMatchSummary");
                if (oldDs != null) Object.DestroyImmediate(oldDs.gameObject);
            }

            // 1. MatchStatsHUD (top-right between levelProgressText and Settings Button)
            GameObject statsHud = CreateSlicedBox("MatchStatsHUD", root.transform, new Color(0.08f, 0.11f, 0.16f, 0.88f), spCard);
            RectTransform shRt = statsHud.GetComponent<RectTransform>();
            shRt.anchorMin = new Vector2(1f, 1f);
            shRt.anchorMax = new Vector2(1f, 1f);
            shRt.pivot = new Vector2(1f, 1f);
            shRt.anchoredPosition = new Vector2(-212f, -52f);
            shRt.sizeDelta = new Vector2(316f, 92f);
            AddOutline(statsHud, new Color(ColGold.r, ColGold.g, ColGold.b, 0.82f), 1.6f);

            // Render beneath popups (PanelSetting / PanelVictory / PanelDefeat)
            Transform panelSetting = root.transform.Find("PanelSetting");
            if (panelSetting != null)
                statsHud.transform.SetSiblingIndex(panelSetting.GetSiblingIndex());

            if (spLeaderboard != null)
            {
                GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ic.transform.SetParent(statsHud.transform, false);
                Image icImg = ic.GetComponent<Image>();
                icImg.sprite = spLeaderboard;
                icImg.preserveAspect = true;
                icImg.raycastTarget = false;
                RectTransform icRt = ic.GetComponent<RectTransform>();
                icRt.anchorMin = new Vector2(0f, 0.5f);
                icRt.anchorMax = new Vector2(0f, 0.5f);
                icRt.pivot = new Vector2(0f, 0.5f);
                icRt.anchoredPosition = new Vector2(14f, 0f);
                icRt.sizeDelta = new Vector2(54f, 54f);
            }

            TextMeshProUGUI killTxt = CreateText("KillText", statsHud.transform, font, "HẠ GỤC: 0", 24, new Color(1f, 0.45f, 0.45f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
            killTxt.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            killTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            killTxt.rectTransform.offsetMin = new Vector2(80f, 0f);
            killTxt.rectTransform.offsetMax = new Vector2(-14f, -8f);
            killTxt.textWrappingMode = TextWrappingModes.NoWrap;

            TextMeshProUGUI scoreTxt = CreateText("ScoreText", statsHud.transform, font, "ĐIỂM: 0", 24, ColGold, TextAlignmentOptions.Left, FontStyles.Bold);
            scoreTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            scoreTxt.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            scoreTxt.rectTransform.offsetMin = new Vector2(80f, 8f);
            scoreTxt.rectTransform.offsetMax = new Vector2(-14f, 0f);
            scoreTxt.textWrappingMode = TextWrappingModes.NoWrap;

            // 2. Victory & Defeat AWS Match Summary strip (fits cleanly inside lower space below Menu Button y=-211.5)
            TextMeshProUGUI vSummaryTxt = null;
            if (victoryImg != null)
                vSummaryTxt = CreateSummaryStrip(victoryImg, font);

            TextMeshProUGUI dSummaryTxt = null;
            if (defeatImg != null)
                dSummaryTxt = CreateSummaryStrip(defeatImg, font);

            // 3. Fix responsive HUD anchors (exact 0px delta at 1920x1080, locked properly on 4:3 / 16:10 / 21:9)
            Transform hpBarTr = root.transform.Find("HPBar");
            if (hpBarTr is RectTransform hpRt)
            {
                hpRt.anchorMin = new Vector2(0f, 1f);
                hpRt.anchorMax = new Vector2(0f, 1f);
                hpRt.pivot = new Vector2(0.5f, 0.5f);
                hpRt.anchoredPosition = new Vector2(321.5f, -78f);
                hpRt.sizeDelta = new Vector2(587f, 83.9f);

                Transform hpChildTr = hpBarTr.Find("Image");
                if (hpChildTr is RectTransform hpChildRt)
                {
                    hpChildRt.anchorMin = new Vector2(0.5f, 0.5f);
                    hpChildRt.anchorMax = new Vector2(0.5f, 0.5f);
                    hpChildRt.pivot = new Vector2(0.5f, 0.5f);
                    hpChildRt.anchoredPosition = Vector2.zero;
                    hpChildRt.sizeDelta = new Vector2(587f, 83.9f);
                }
            }

            Transform expBarTr = root.transform.Find("ExpBar");
            if (expBarTr is RectTransform expRt)
            {
                expRt.anchorMin = new Vector2(0.5f, 0f);
                expRt.anchorMax = new Vector2(0.5f, 0f);
                expRt.pivot = new Vector2(0.5f, 0.5f);
                expRt.anchoredPosition = new Vector2(0.9f, 148.4f);
            }

            Transform bossBarTr = root.transform.Find("HpBossBar");
            if (bossBarTr is RectTransform bossRt)
            {
                bossRt.anchorMin = new Vector2(0.5f, 1f);
                bossRt.anchorMax = new Vector2(0.5f, 1f);
                bossRt.pivot = new Vector2(0.5f, 0.5f);
                bossRt.anchoredPosition = new Vector2(-10f, -250f);
            }

            // Wire references onto PlayerUIManager
            if (uiMgr != null)
            {
                SerializedObject so = new SerializedObject(uiMgr);
                SetObjectProp(so, "matchKillText", killTxt);
                SetObjectProp(so, "matchScoreText", scoreTxt);
                SetObjectProp(so, "victorySummaryText", vSummaryTxt);
                SetObjectProp(so, "defeatSummaryText", dSummaryTxt);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(uiMgr);
            }
            else
            {
                Debug.LogWarning("[Group1SceneUIBuilder] PlayerUIManager not found on Canvas.prefab!");
            }

            SetLayerRecursively(root, 5);
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Debug.Log($"[Group1SceneUIBuilder] Built & saved AWS Gameplay HUD + Summaries in '{prefabPath}'!");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static TextMeshProUGUI CreateSummaryStrip(Transform parent, TMP_FontAsset font)
    {
        GameObject strip = CreateSlicedBox("AwsMatchSummary", parent, new Color(0.08f, 0.11f, 0.16f, 0.92f), spCard);
        RectTransform rt = strip.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 22f);
        rt.sizeDelta = new Vector2(880f, 76f);
        AddOutline(strip, new Color(ColGold.r, ColGold.g, ColGold.b, 0.8f), 1.4f);

        TextMeshProUGUI txt = CreateText("SummaryText", strip.transform, font,
            "Tiêu diệt: <color=#FF6B6B>42</color>   •   Sinh tồn: <color=#5CC2FF>02:15</color>   •   Điểm BXH: <color=#F5B82E>1,190</color>\n<size=80%><color=#9AA5B4>Đã ghi nhận điểm Bảng Xếp Hạng & tiến độ Nhiệm vụ ngày</color></size>",
            20, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 18f, 6f, 18f, 6f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 13;
        txt.fontSizeMax = 21;
        return txt;
    }

    // (Legacy google button menu item removed; StartGame UI is now built by StartGameUIBuilder)

    // =========================================================================
    // MODAL BUILDERS (with Edit-Mode Preview Data)
    // =========================================================================
    internal static void BuildLeaderboardModal(Transform parent, Group1MainMenuUI ctrl, TMP_FontAsset font)
    {
        GameObject modal = CreateModalShell("LeaderboardModal", parent, new Vector2(1380f, 840f),
            "BẢNG XẾP HẠNG", spLeaderboard, null, font,
            out Transform header, out Transform body, out Button closeBtn, out _);

        Button refreshBtn = CreateActionButton("BtnRefresh", header, "LÀM MỚI", ColBlue, new Vector2(160f, 50f), font);
        AnchorRight(refreshBtn.GetComponent<RectTransform>(), -94f, 0f);

        GameObject tabBar = CreateBox("TabBar", body, Color.clear);
        tabBar.GetComponent<Image>().raycastTarget = false;
        RectTransform tabRt = tabBar.GetComponent<RectTransform>();
        tabRt.anchorMin = new Vector2(0f, 1f);
        tabRt.anchorMax = new Vector2(1f, 1f);
        tabRt.pivot = new Vector2(0.5f, 1f);
        tabRt.anchoredPosition = new Vector2(0f, -14f);
        tabRt.sizeDelta = new Vector2(-48f, 58f);
        HorizontalLayoutGroup hlg = tabBar.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 16f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;

        Button tabGlobal = CreateActionButton("TabGlobal", tabBar.transform, "TOÀN BẢNG", ColGoldBtn, Vector2.zero, font);
        Button tabWeekly = CreateActionButton("TabWeekly", tabBar.transform, "TUẦN NÀY (THƯỞNG TOP 3)", ColCard, Vector2.zero, font);

        TextMeshProUGUI prizeBanner = CreateText("PrizeBanner", body, font,
            "Thưởng Top tuần (Tự động phát 00:00 Thứ Hai):  #1 +2,000 Vàng  •  #2 +1,200 Vàng  •  #3 +700 Vàng",
            19, ColGold, TextAlignmentOptions.Center, FontStyles.Normal);
        RectTransform pRt = prizeBanner.rectTransform;
        pRt.anchorMin = new Vector2(0f, 1f);
        pRt.anchorMax = new Vector2(1f, 1f);
        pRt.pivot = new Vector2(0.5f, 1f);
        pRt.anchoredPosition = new Vector2(0f, -82f);
        pRt.sizeDelta = new Vector2(-48f, 30f);

        TextMeshProUGUI statusTxt = CreateText("Status", body, font, "Bảng xếp hạng chiến binh xuất sắc nhất", 18, ColMuted, TextAlignmentOptions.Center, FontStyles.Italic);
        RectTransform sRt = statusTxt.rectTransform;
        sRt.anchorMin = new Vector2(0f, 1f);
        sRt.anchorMax = new Vector2(1f, 1f);
        sRt.pivot = new Vector2(0.5f, 1f);
        sRt.anchoredPosition = new Vector2(0f, -114f);
        sRt.sizeDelta = new Vector2(-48f, 28f);

        GameObject colHdr = CreateSlicedBox("ColumnHeader", body, ColPanelHeader, spCard);
        RectTransform chRt = colHdr.GetComponent<RectTransform>();
        chRt.anchorMin = new Vector2(0f, 1f);
        chRt.anchorMax = new Vector2(1f, 1f);
        chRt.pivot = new Vector2(0.5f, 1f);
        chRt.anchoredPosition = new Vector2(0f, -148f);
        chRt.sizeDelta = new Vector2(-48f, 48f);
        BuildLeaderboardRowCells(colHdr.transform, font, "HẠNG", "NGƯỜI CHƠI", "HẠ GỤC", "THỜI GIAN", "MÀN", "ĐIỂM", ColGold, true);

        GameObject scroll = CreateScrollView("LeaderboardScroll", body, out RectTransform content, 8f);
        RectTransform scRt = scroll.GetComponent<RectTransform>();
        scRt.anchorMin = Vector2.zero;
        scRt.anchorMax = Vector2.one;
        scRt.offsetMin = new Vector2(24f, 92f);
        scRt.offsetMax = new Vector2(-24f, -204f);

        // Pre-populate 5 Edit-Mode preview rows
        string[] pNames = { "SlayerVN", "Hunter99", "GhostOps", "Bạn (Bạn)", "Rookie01" };
        string[] pKills = { "184", "152", "129", "96", "64" };
        string[] pTimes = { "312s", "278s", "245s", "190s", "142s" };
        string[] pLvls  = { "Lv.3", "Lv.3", "Lv.2", "Lv.2", "Lv.1" };
        string[] pScore = { "3,364", "2,976", "2,480", "1,840", "1,024" };

        for (int i = 0; i < 5; i++)
        {
            bool isMe = i == 3;
            Color bg = isMe ? ColHighlight : (i % 2 == 0 ? ColCard : ColCardAlt);
            GameObject row = CreateSlicedBox($"PreviewRow_{i}", content, bg, spCard);
            row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 56f);
            row.AddComponent<LayoutElement>().preferredHeight = 56f;
            if (isMe || i < 3)
            {
                Color outline = i == 0 ? ColGold : (i == 1 ? ColSilver : (i == 2 ? ColBronze : ColGold));
                AddOutline(row, outline, isMe ? 2.2f : 1.3f);
            }
            Color rankCol = i == 0 ? ColGold : (i == 1 ? ColSilver : (i == 2 ? ColBronze : Color.white));
            BuildLeaderboardRowCells(row.transform, font, $"#{i + 1}", pNames[i], pKills[i], pTimes[i], pLvls[i], pScore[i], rankCol, false);
        }

        GameObject footer = CreateSlicedBox("MyRankFooter", body, ColPanelHeader, spCard);
        RectTransform fRt = footer.GetComponent<RectTransform>();
        fRt.anchorMin = new Vector2(0f, 0f);
        fRt.anchorMax = new Vector2(1f, 0f);
        fRt.pivot = new Vector2(0.5f, 0f);
        fRt.anchoredPosition = new Vector2(0f, 18f);
        fRt.sizeDelta = new Vector2(-48f, 62f);
        AddOutline(footer, ColGold, 2f);

        TextMeshProUGUI myRankTxt = CreateText("MyRankText", footer.transform, font,
            "Hạng của bạn: <color=#F5B82E>#4</color>   |   Điểm cao nhất: <color=#F5B82E>1,840</color>   |   Hạ gục: 96   |   Màn: Lv.2",
            22, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(myRankTxt.rectTransform, 18f, 4f, 18f, 4f);

        modal.SetActive(false);

        ctrl.lbModal = modal;
        ctrl.lbCloseBtn = closeBtn;
        ctrl.lbRefreshBtn = refreshBtn;
        ctrl.lbGlobalTabBtn = tabGlobal;
        ctrl.lbWeeklyTabBtn = tabWeekly;
        ctrl.lbPrizeBanner = prizeBanner;
        ctrl.lbStatusText = statusTxt;
        ctrl.lbListContent = content;
        ctrl.lbMyRankText = myRankTxt;
    }

    internal static void BuildShopModal(Transform parent, Group1MainMenuUI ctrl, TMP_FontAsset font)
    {
        GameObject modal = CreateModalShell("ShopModal", parent, new Vector2(1480f, 880f),
            "CỬA HÀNG & VŨ KHÍ", spShop, spCoin, font,
            out _, out Transform body, out Button closeBtn, out TextMeshProUGUI goldTxt);

        GameObject tabBar = CreateBox("TabBar", body, Color.clear);
        tabBar.GetComponent<Image>().raycastTarget = false;
        RectTransform tabRt = tabBar.GetComponent<RectTransform>();
        tabRt.anchorMin = new Vector2(0f, 1f);
        tabRt.anchorMax = new Vector2(1f, 1f);
        tabRt.pivot = new Vector2(0.5f, 1f);
        tabRt.anchoredPosition = new Vector2(0f, -14f);
        tabRt.sizeDelta = new Vector2(-48f, 58f);
        HorizontalLayoutGroup hlg = tabBar.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 16f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;

        Button tabChars   = CreateActionButton("TabChars", tabBar.transform, "CHUYÊN MÔN (9)", ColBlue, Vector2.zero, font);
        Button tabWeapons = CreateActionButton("TabWeapons", tabBar.transform, "NÂNG CẤP VŨ KHÍ (3)", ColCard, Vector2.zero, font);

        TextMeshProUGUI statusTxt = CreateText("ShopStatus", body, font, "Dùng Vàng mở khóa chuyên môn chiến đấu & nâng cấp vũ khí", 19, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        RectTransform sRt = statusTxt.rectTransform;
        sRt.anchorMin = new Vector2(0f, 1f);
        sRt.anchorMax = new Vector2(1f, 1f);
        sRt.pivot = new Vector2(0.5f, 1f);
        sRt.anchoredPosition = new Vector2(0f, -80f);
        sRt.sizeDelta = new Vector2(-48f, 34f);

        GameObject charScroll = CreateGridScrollView("ShopCharScroll", body, out RectTransform charGrid,
            new Vector2(442f, 188f), new Vector2(16f, 12f), 3);
        charGrid.GetComponent<GridLayoutGroup>().padding = new RectOffset(10, 10, 10, 10);
        RectTransform cRt = charScroll.GetComponent<RectTransform>();
        cRt.anchorMin = Vector2.zero;
        cRt.anchorMax = Vector2.one;
        cRt.offsetMin = new Vector2(24f, 24f);
        cRt.offsetMax = new Vector2(-24f, -120f);

        // Pre-populate all 9 real character cards
        for (int i = 0; i < 9; i++)
        {
            bool isSelected = i == 0;
            GameObject card = CreateSlicedBox($"Char_{i}", charGrid, isSelected ? ColHighlight : ColCard, spCard);
            AddOutline(card, isSelected ? ColEmerald : ColBorder, isSelected ? 2.4f : 1.4f);

            GameObject portBg = CreateSlicedBox("PortraitBg", card.transform, new Color(0.07f, 0.09f, 0.12f, 1f), spCard);
            RectTransform pbgRt = portBg.GetComponent<RectTransform>();
            pbgRt.anchorMin = new Vector2(0f, 1f);
            pbgRt.anchorMax = new Vector2(0f, 1f);
            pbgRt.pivot = new Vector2(0f, 1f);
            pbgRt.anchoredPosition = new Vector2(12f, -12f);
            pbgRt.sizeDelta = new Vector2(92f, 92f);
            AddOutline(portBg, isSelected ? ColEmerald : ColBorder, 1.4f);

            Sprite pSp = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Resources/ShopIcons/char_{i}.png");
            if (pSp != null)
            {
                GameObject imgObj = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
                imgObj.transform.SetParent(portBg.transform, false);
                Image img = imgObj.GetComponent<Image>();
                img.sprite = pSp;
                img.preserveAspect = true;
                img.raycastTarget = false;
                Stretch(img.rectTransform, 6f, 6f, 6f, 6f);
            }

            TextMeshProUGUI nameTxt = CreateText("Name", card.transform, font, HeroNames[i], 23, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
            nameTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            nameTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            nameTxt.rectTransform.pivot = new Vector2(0f, 1f);
            nameTxt.rectTransform.anchoredPosition = new Vector2(118f, -14f);
            nameTxt.rectTransform.sizeDelta = new Vector2(-130f, 32f);

            TextMeshProUGUI perkTxt = CreateText("Perk", card.transform, font, HeroPerks[i], 18, ColGold, TextAlignmentOptions.TopLeft, FontStyles.Normal);
            perkTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            perkTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            perkTxt.rectTransform.pivot = new Vector2(0f, 1f);
            perkTxt.rectTransform.anchoredPosition = new Vector2(118f, -48f);
            perkTxt.rectTransform.sizeDelta = new Vector2(-130f, 58f);

            string btnLabel = isSelected ? "ĐANG DÙNG" : $"MUA  •  {HeroPrices[i]:N0} VÀNG";
            Color btnCol = isSelected ? ColEmerald : ColGoldBtn;
            Button actionBtn = CreateActionButton("ActionBtn", card.transform, btnLabel, btnCol, Vector2.zero, font);
            actionBtn.interactable = !isSelected;
            RectTransform bRt = actionBtn.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 0f);
            bRt.anchorMax = new Vector2(1f, 0f);
            bRt.pivot = new Vector2(0.5f, 0f);
            bRt.anchoredPosition = new Vector2(0f, 10f);
            bRt.sizeDelta = new Vector2(-24f, 46f);
        }

        GameObject weaponScroll = CreateScrollView("ShopWeaponScroll", body, out RectTransform weaponList, 18f);
        RectTransform wRt = weaponScroll.GetComponent<RectTransform>();
        wRt.anchorMin = Vector2.zero;
        wRt.anchorMax = Vector2.one;
        wRt.offsetMin = new Vector2(24f, 24f);
        wRt.offsetMax = new Vector2(-24f, -120f);

        // Pre-populate all 3 real weapon upgrade cards
        string[] wIds   = { "pistol", "rifle", "shotgun" };
        string[] wNames = { "Súng Lục (Pistol)", "Súng Trường (Rifle)", "Shotgun" };
        int[]    wCosts = { 150, 200, 250 };
        for (int i = 0; i < 3; i++)
        {
            GameObject card = CreateSlicedBox($"Weapon_{wIds[i]}", weaponList, ColCard, spCard);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 180f);
            card.AddComponent<LayoutElement>().preferredHeight = 180f;
            AddOutline(card, ColGold, 1.8f);

            GameObject iconBg = CreateSlicedBox("IconBg", card.transform, new Color(0.07f, 0.09f, 0.12f, 1f), spCard);
            RectTransform ibRt = iconBg.GetComponent<RectTransform>();
            ibRt.anchorMin = new Vector2(0f, 0.5f);
            ibRt.anchorMax = new Vector2(0f, 0.5f);
            ibRt.pivot = new Vector2(0f, 0.5f);
            ibRt.anchoredPosition = new Vector2(24f, 0f);
            ibRt.sizeDelta = new Vector2(174f, 124f);
            AddOutline(iconBg, ColBorder, 1.4f);

            Sprite wSp = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Resources/ShopIcons/weapon_{wIds[i]}.png");
            if (wSp != null)
            {
                GameObject imgObj = new GameObject("Sprite", typeof(RectTransform), typeof(Image));
                imgObj.transform.SetParent(iconBg.transform, false);
                Image img = imgObj.GetComponent<Image>();
                img.sprite = wSp;
                img.preserveAspect = true;
                img.raycastTarget = false;
                Stretch(img.rectTransform, 10f, 10f, 10f, 10f);
            }

            TextMeshProUGUI titleTxt = CreateText("Title", card.transform, font, $"{wNames[i]}   <color=#F5B82E>Lv.1/10</color>", 26, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTxt.rectTransform.pivot = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchoredPosition = new Vector2(222f, -26f);
            titleTxt.rectTransform.sizeDelta = new Vector2(-510f, 38f);

            TextMeshProUGUI descTxt = CreateText("Desc", card.transform, font, "+12% Sát thương, +4% Tốc bắn, +10% Đạn / cấp", 19, ColMuted, TextAlignmentOptions.Left, FontStyles.Normal);
            descTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            descTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            descTxt.rectTransform.pivot = new Vector2(0f, 1f);
            descTxt.rectTransform.anchoredPosition = new Vector2(222f, -72f);
            descTxt.rectTransform.sizeDelta = new Vector2(-510f, 32f);

            TextMeshProUGUI bonusTxt = CreateText("Bonus", card.transform, font,
                "Hiệu ứng hiện tại:  <color=#38D67A>DMG +0%</color>  •  <color=#5CC2FF>Tốc bắn +0%</color>  •  <color=#F5B82E>Đạn +0%</color>",
                20, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
            bonusTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            bonusTxt.rectTransform.anchorMax = new Vector2(1f, 0f);
            bonusTxt.rectTransform.pivot = new Vector2(0f, 0f);
            bonusTxt.rectTransform.anchoredPosition = new Vector2(222f, 28f);
            bonusTxt.rectTransform.sizeDelta = new Vector2(-510f, 36f);

            Button upBtn = CreateActionButton("UpgradeBtn", card.transform, $"NÂNG CẤP\n{wCosts[i]:N0} VÀNG", ColGoldBtn, new Vector2(252f, 92f), font);
            AnchorRight(upBtn.GetComponent<RectTransform>(), -24f, 0f);
        }

        weaponScroll.SetActive(false);
        modal.SetActive(false);

        ctrl.shopModal = modal;
        ctrl.shopCloseBtn = closeBtn;
        ctrl.shopCharTabBtn = tabChars;
        ctrl.shopWeaponTabBtn = tabWeapons;
        ctrl.shopGoldText = goldTxt;
        ctrl.shopStatusText = statusTxt;
        ctrl.shopCharScroll = charScroll;
        ctrl.shopCharGrid = charGrid;
        ctrl.shopWeaponScroll = weaponScroll;
        ctrl.shopWeaponList = weaponList;
    }

    internal static void BuildQuestsModal(Transform parent, Group1MainMenuUI ctrl, TMP_FontAsset font)
    {
        GameObject modal = CreateModalShell("QuestsModal", parent, new Vector2(1380f, 840f),
            "NHIỆM VỤ & ĐIỂM DANH", spQuest, spCoin, font,
            out _, out Transform body, out Button closeBtn, out TextMeshProUGUI goldTxt);

        GameObject tabBar = CreateBox("TabBar", body, Color.clear);
        tabBar.GetComponent<Image>().raycastTarget = false;
        RectTransform tabRt = tabBar.GetComponent<RectTransform>();
        tabRt.anchorMin = new Vector2(0f, 1f);
        tabRt.anchorMax = new Vector2(1f, 1f);
        tabRt.pivot = new Vector2(0.5f, 1f);
        tabRt.anchoredPosition = new Vector2(0f, -14f);
        tabRt.sizeDelta = new Vector2(-48f, 58f);
        HorizontalLayoutGroup hlg = tabBar.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 16f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;

        Button tabCheckIn = CreateActionButton("TabCheckIn", tabBar.transform, "ĐIỂM DANH 7 NGÀY", ColGoldBtn, Vector2.zero, font);
        Button tabDaily   = CreateActionButton("TabDaily", tabBar.transform, "NHIỆM VỤ NGÀY", ColCard, Vector2.zero, font);

        TextMeshProUGUI statusTxt = CreateText("QuestStatus", body, font, "Chuỗi điểm danh: 0/7 ngày  •  Làm mới lúc 00:00 hằng ngày", 19, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        RectTransform sRt = statusTxt.rectTransform;
        sRt.anchorMin = new Vector2(0f, 1f);
        sRt.anchorMax = new Vector2(1f, 1f);
        sRt.pivot = new Vector2(0.5f, 1f);
        sRt.anchoredPosition = new Vector2(0f, -80f);
        sRt.sizeDelta = new Vector2(-48f, 34f);

        GameObject checkInSection = new GameObject("CheckInSection", typeof(RectTransform));
        checkInSection.transform.SetParent(body, false);
        Stretch(checkInSection.GetComponent<RectTransform>(), 24f, 24f, 24f, 120f);

        GameObject gridObj = new GameObject("CheckInGrid", typeof(RectTransform));
        gridObj.transform.SetParent(checkInSection.transform, false);
        RectTransform gRt = gridObj.GetComponent<RectTransform>();
        gRt.anchorMin = new Vector2(0f, 0.20f);
        gRt.anchorMax = new Vector2(1f, 1f);
        gRt.offsetMin = Vector2.zero;
        gRt.offsetMax = Vector2.zero;
        GridLayoutGroup glg = gridObj.AddComponent<GridLayoutGroup>();
        glg.cellSize = new Vector2(300f, 198f);
        glg.spacing = new Vector2(22f, 22f);
        glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 4;
        glg.childAlignment = TextAnchor.MiddleCenter;

        // Pre-populate 7 real check-in day tiles
        int[] checkRewards = { 100, 150, 200, 300, 400, 500, 1000 };
        for (int i = 0; i < checkRewards.Length; i++)
        {
            int day = i + 1;
            bool isToday = day == 1;
            bool isGrand = day == 7;
            Color bg = isToday ? ColHighlight : (isGrand ? new Color(0.18f, 0.16f, 0.24f, 1f) : ColCard);
            Color outline = isToday ? ColGold : (isGrand ? ColGold : ColBorder);

            GameObject tile = CreateSlicedBox($"Day_{day}", gridObj.transform, bg, spCard);
            AddOutline(tile, outline, (isToday || isGrand) ? 2.6f : 1.5f);

            TextMeshProUGUI dayTxt = CreateText("DayLabel", tile.transform, font, isToday ? $"NGÀY {day} (HÔM NAY)" : $"NGÀY {day}", 19, isToday || isGrand ? ColGold : Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            dayTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            dayTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            dayTxt.rectTransform.pivot = new Vector2(0.5f, 1f);
            dayTxt.rectTransform.anchoredPosition = new Vector2(0f, -12f);
            dayTxt.rectTransform.sizeDelta = new Vector2(-12f, 28f);

            if (spGift != null)
            {
                GameObject iconObj = new GameObject("Gift", typeof(RectTransform), typeof(Image));
                iconObj.transform.SetParent(tile.transform, false);
                Image img = iconObj.GetComponent<Image>();
                img.sprite = spGift;
                img.preserveAspect = true;
                img.raycastTarget = false;
                RectTransform irt = iconObj.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.5f, 0.5f);
                irt.anchorMax = new Vector2(0.5f, 0.5f);
                irt.anchoredPosition = new Vector2(0f, 4f);
                irt.sizeDelta = new Vector2(isGrand ? 92f : 78f, isGrand ? 92f : 78f);
            }

            TextMeshProUGUI rTxt = CreateText("Reward", tile.transform, font, $"+{checkRewards[i]:N0} VÀNG", 21, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
            rTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
            rTxt.rectTransform.anchorMax = new Vector2(1f, 0f);
            rTxt.rectTransform.pivot = new Vector2(0.5f, 0f);
            rTxt.rectTransform.anchoredPosition = new Vector2(0f, 12f);
            rTxt.rectTransform.sizeDelta = new Vector2(-12f, 30f);
        }

        Button checkInBtn = CreateActionButton("BtnDoCheckIn", checkInSection.transform, "ĐIỂM DANH NGÀY 1", ColEmerald, new Vector2(440f, 74f), font);
        RectTransform cbRt = checkInBtn.GetComponent<RectTransform>();
        cbRt.anchorMin = new Vector2(0.5f, 0f);
        cbRt.anchorMax = new Vector2(0.5f, 0f);
        cbRt.pivot = new Vector2(0.5f, 0f);
        cbRt.anchoredPosition = new Vector2(0f, 16f);
        TextMeshProUGUI checkInLabel = checkInBtn.GetComponentInChildren<TextMeshProUGUI>();

        GameObject dailySection = CreateScrollView("DailyQuestScroll", body, out RectTransform dailyList, 18f);
        RectTransform dqRt = dailySection.GetComponent<RectTransform>();
        dqRt.anchorMin = Vector2.zero;
        dqRt.anchorMax = Vector2.one;
        dqRt.offsetMin = new Vector2(24f, 24f);
        dqRt.offsetMax = new Vector2(-24f, -120f);

        // Pre-populate 3 real daily quests
        string[] qTitles  = { "Tiêu diệt 30 Zombie", "Hoàn thành 1 màn chơi", "Nâng cấp chỉ số / vũ khí" };
        int[]    qProg    = { 12, 1, 0 };
        int[]    qTarget  = { 30, 1, 1 };
        int[]    qRewards = { 200, 300, 150 };
        for (int i = 0; i < 3; i++)
        {
            bool canClaim = qProg[i] >= qTarget[i];
            GameObject card = CreateSlicedBox($"PreviewQuest_{i}", dailyList, ColCard, spCard);
            card.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 152f);
            card.AddComponent<LayoutElement>().preferredHeight = 152f;
            AddOutline(card, canClaim ? ColEmerald : ColBlue, canClaim ? 2.5f : 1.5f);

            TextMeshProUGUI titleTxt = CreateText("Title", card.transform, font, qTitles[i], 25, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
            titleTxt.rectTransform.anchorMin = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchorMax = new Vector2(1f, 1f);
            titleTxt.rectTransform.pivot = new Vector2(0f, 1f);
            titleTxt.rectTransform.anchoredPosition = new Vector2(26f, -20f);
            titleTxt.rectTransform.sizeDelta = new Vector2(-340f, 38f);

            GameObject barBg = CreateSlicedBox("BarBg", card.transform, new Color(0.07f, 0.09f, 0.12f, 1f), spBar);
            RectTransform barBgRt = barBg.GetComponent<RectTransform>();
            barBgRt.anchorMin = new Vector2(0f, 0f);
            barBgRt.anchorMax = new Vector2(1f, 0f);
            barBgRt.pivot = new Vector2(0f, 0f);
            barBgRt.anchoredPosition = new Vector2(26f, 28f);
            barBgRt.sizeDelta = new Vector2(-360f, 34f);
            AddOutline(barBg, ColBorder, 1.2f);

            float fill = Mathf.Clamp01((float)qProg[i] / qTarget[i]);
            if (fill > 0f)
            {
                GameObject barFill = CreateSlicedBox("BarFill", barBg.transform, canClaim ? ColEmerald : ColBlue, spBar);
                RectTransform bfRt = barFill.GetComponent<RectTransform>();
                bfRt.anchorMin = Vector2.zero;
                bfRt.anchorMax = new Vector2(fill, 1f);
                bfRt.offsetMin = Vector2.zero;
                bfRt.offsetMax = Vector2.zero;
            }

            TextMeshProUGUI pTxt = CreateText("ProgressText", barBg.transform, font, $"{qProg[i]} / {qTarget[i]}", 18, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(pTxt.rectTransform, 6f, 0f, 6f, 0f);

            if (spCoin != null)
            {
                GameObject cObj = new GameObject("Coin", typeof(RectTransform), typeof(Image));
                cObj.transform.SetParent(card.transform, false);
                Image cImg = cObj.GetComponent<Image>();
                cImg.sprite = spCoin;
                cImg.preserveAspect = true;
                cImg.raycastTarget = false;
                RectTransform cRt = cObj.GetComponent<RectTransform>();
                cRt.anchorMin = new Vector2(1f, 0.5f);
                cRt.anchorMax = new Vector2(1f, 0.5f);
                cRt.pivot = new Vector2(1f, 0.5f);
                cRt.anchoredPosition = new Vector2(-246f, 28f);
                cRt.sizeDelta = new Vector2(34f, 34f);
            }

            TextMeshProUGUI rTxt = CreateText("RewardTxt", card.transform, font, $"+{qRewards[i]} Vàng", 21, ColGold, TextAlignmentOptions.Right, FontStyles.Bold);
            rTxt.rectTransform.anchorMin = new Vector2(1f, 0.5f);
            rTxt.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            rTxt.rectTransform.pivot = new Vector2(1f, 0.5f);
            rTxt.rectTransform.anchoredPosition = new Vector2(-28f, 28f);
            rTxt.rectTransform.sizeDelta = new Vector2(210f, 34f);

            Button claimBtn = CreateActionButton("ClaimBtn", card.transform, canClaim ? "NHẬN THƯỞNG" : "ĐANG LÀM", canClaim ? ColEmerald : ColDisabledBtn, new Vector2(246f, 54f), font);
            claimBtn.interactable = canClaim;
            RectTransform clRt = claimBtn.GetComponent<RectTransform>();
            clRt.anchorMin = new Vector2(1f, 0.5f);
            clRt.anchorMax = new Vector2(1f, 0.5f);
            clRt.pivot = new Vector2(1f, 0.5f);
            clRt.anchoredPosition = new Vector2(-26f, -24f);
        }

        dailySection.SetActive(false);
        modal.SetActive(false);

        ctrl.questModal = modal;
        ctrl.questCloseBtn = closeBtn;
        ctrl.questCheckInTabBtn = tabCheckIn;
        ctrl.questDailyTabBtn = tabDaily;
        ctrl.questGoldText = goldTxt;
        ctrl.questStatusText = statusTxt;
        ctrl.checkInSection = checkInSection;
        ctrl.checkInGrid = gRt;
        ctrl.checkInActionBtn = checkInBtn;
        ctrl.checkInActionLabel = checkInLabel;
        ctrl.dailyQuestSection = dailySection;
        ctrl.dailyQuestList = dailyList;
    }

    // =========================================================================
    // SHARED UI HELPERS
    // =========================================================================
    private static void BuildLeaderboardRowCells(Transform parent, TMP_FontAsset font, string rank, string name, string kills, string time, string level, string score, Color rankCol, bool bold)
    {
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
            FontStyles st = (bold || i == 0 || i == 5) ? FontStyles.Bold : FontStyles.Normal;
            TextMeshProUGUI t = CreateText($"Col_{i}", parent, font, vals[i], bold ? 19 : 21, col, aligns[i], st);
            t.rectTransform.anchorMin = new Vector2(x, 0f);
            t.rectTransform.anchorMax = new Vector2(x + widths[i], 1f);
            t.rectTransform.offsetMin = new Vector2(14f, 2f);
            t.rectTransform.offsetMax = new Vector2(-14f, -2f);
            x += widths[i];
        }
    }

    private static Button CreateDockButton(Transform parent, string name, string label, Sprite icon, Color accent, TMP_FontAsset font)
    {
        GameObject obj = CreateSlicedBox(name, parent, ColCard, spBtn);
        LayoutElement le = obj.AddComponent<LayoutElement>();
        le.preferredHeight = 136f;
        obj.GetComponent<RectTransform>().sizeDelta = new Vector2(128f, 136f);
        AddOutline(obj, accent, 2f);

        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = obj.GetComponent<Image>();
        AttachClickSound(obj);

        if (icon != null)
        {
            GameObject icObj = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            icObj.transform.SetParent(obj.transform, false);
            Image img = icObj.GetComponent<Image>();
            img.sprite = icon;
            img.preserveAspect = true;
            img.raycastTarget = false;
            RectTransform irt = icObj.GetComponent<RectTransform>();
            irt.anchorMin = new Vector2(0.5f, 1f);
            irt.anchorMax = new Vector2(0.5f, 1f);
            irt.pivot = new Vector2(0.5f, 1f);
            irt.anchoredPosition = new Vector2(0f, -12f);
            irt.sizeDelta = new Vector2(78f, 78f);
        }

        TextMeshProUGUI txt = CreateText("Label", obj.transform, font, label, 18, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        RectTransform trt = txt.rectTransform;
        trt.anchorMin = new Vector2(0f, 0f);
        trt.anchorMax = new Vector2(1f, 0f);
        trt.pivot = new Vector2(0.5f, 0f);
        trt.anchoredPosition = new Vector2(0f, 10f);
        trt.sizeDelta = new Vector2(-10f, 30f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 12;
        txt.fontSizeMax = 19;

        return btn;
    }

    private static GameObject CreateModalShell(string name, Transform parent, Vector2 size, string title, Sprite icon, Sprite coinIcon, TMP_FontAsset font,
        out Transform headerOut, out Transform bodyOut, out Button closeBtnOut, out TextMeshProUGUI goldOut)
    {
        GameObject backdrop = CreateBox(name, parent, ColBackdrop);
        Stretch(backdrop.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        GameObject panel = CreateSlicedBox("Panel", backdrop.transform, ColPanel, spPanel);
        RectTransform pRt = panel.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0.5f, 0.5f);
        pRt.anchorMax = new Vector2(0.5f, 0.5f);
        pRt.sizeDelta = size;
        AddOutline(panel, ColGold, 2.2f);

        GameObject header = CreateSlicedBox("Header", panel.transform, ColPanelHeader, spCard);
        RectTransform hRt = header.GetComponent<RectTransform>();
        hRt.anchorMin = new Vector2(0f, 1f);
        hRt.anchorMax = new Vector2(1f, 1f);
        hRt.pivot = new Vector2(0.5f, 1f);
        hRt.anchoredPosition = new Vector2(0f, -6f);
        hRt.sizeDelta = new Vector2(-12f, 80f);

        if (icon != null)
        {
            GameObject icObj = new GameObject("HeaderIcon", typeof(RectTransform), typeof(Image));
            icObj.transform.SetParent(header.transform, false);
            Image icImg = icObj.GetComponent<Image>();
            icImg.sprite = icon;
            icImg.preserveAspect = true;
            icImg.raycastTarget = false;
            RectTransform icRt = icObj.GetComponent<RectTransform>();
            icRt.anchorMin = new Vector2(0f, 0.5f);
            icRt.anchorMax = new Vector2(0f, 0.5f);
            icRt.pivot = new Vector2(0f, 0.5f);
            icRt.anchoredPosition = new Vector2(20f, 0f);
            icRt.sizeDelta = new Vector2(58f, 58f);
        }

        TextMeshProUGUI tTxt = CreateText("Title", header.transform, font, title, 32, ColGold, TextAlignmentOptions.Left, FontStyles.Bold);
        tTxt.rectTransform.anchorMin = new Vector2(0f, 0f);
        tTxt.rectTransform.anchorMax = new Vector2(0.6f, 1f);
        tTxt.rectTransform.offsetMin = new Vector2(92f, 0f);
        tTxt.rectTransform.offsetMax = Vector2.zero;

        goldOut = null;
        if (coinIcon != null)
        {
            GameObject goldPill = CreateSlicedBox("GoldPill", header.transform, new Color(0.07f, 0.09f, 0.12f, 1f), spCard);
            RectTransform gpRt = goldPill.GetComponent<RectTransform>();
            gpRt.sizeDelta = new Vector2(224f, 50f);
            AnchorRight(gpRt, -94f, 0f);
            AddOutline(goldPill, ColGold, 1.6f);

            GameObject cObj = new GameObject("CoinIcon", typeof(RectTransform), typeof(Image));
            cObj.transform.SetParent(goldPill.transform, false);
            Image cImg = cObj.GetComponent<Image>();
            cImg.sprite = coinIcon;
            cImg.preserveAspect = true;
            cImg.raycastTarget = false;
            RectTransform cRt = cObj.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 0.5f);
            cRt.anchorMax = new Vector2(0f, 0.5f);
            cRt.pivot = new Vector2(0f, 0.5f);
            cRt.anchoredPosition = new Vector2(10f, 0f);
            cRt.sizeDelta = new Vector2(36f, 36f);

            goldOut = CreateText("GoldValue", goldPill.transform, font, "1,250", 24, ColGold, TextAlignmentOptions.Right, FontStyles.Bold);
            Stretch(goldOut.rectTransform, 52f, 2f, 16f, 2f);
        }

        closeBtnOut = CreateActionButton("BtnClose", header.transform, "X", ColDanger, new Vector2(58f, 52f), font);
        AnchorRight(closeBtnOut.GetComponent<RectTransform>(), -16f, 0f);

        GameObject body = new GameObject("Body", typeof(RectTransform));
        body.transform.SetParent(panel.transform, false);
        RectTransform bRt = body.GetComponent<RectTransform>();
        bRt.anchorMin = Vector2.zero;
        bRt.anchorMax = Vector2.one;
        bRt.offsetMin = Vector2.zero;
        bRt.offsetMax = new Vector2(0f, -86f);

        headerOut = header.transform;
        bodyOut = body.transform;
        return backdrop;
    }

    private static GameObject CreateScrollView(string name, Transform parent, out RectTransform contentOut, float spacing)
    {
        GameObject scrollObj = CreateSlicedBox(name, parent, new Color(0.06f, 0.08f, 0.11f, 0.78f), spCard);
        ScrollRect sr = scrollObj.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 36f;

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
        viewport.transform.SetParent(scrollObj.transform, false);
        Stretch(viewport.GetComponent<RectTransform>(), 8f, 8f, 8f, 8f);
        viewport.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.01f);
        viewport.GetComponent<Mask>().showMaskGraphic = false;

        GameObject content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);
        contentOut = content.GetComponent<RectTransform>();
        contentOut.anchorMin = new Vector2(0f, 1f);
        contentOut.anchorMax = new Vector2(1f, 1f);
        contentOut.pivot = new Vector2(0.5f, 1f);
        contentOut.offsetMin = Vector2.zero;
        contentOut.offsetMax = Vector2.zero;

        VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(8, 8, 8, 8);
        vlg.spacing = spacing;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        sr.viewport = viewport.GetComponent<RectTransform>();
        sr.content = contentOut;
        return scrollObj;
    }

    private static GameObject CreateGridScrollView(string name, Transform parent, out RectTransform contentOut, Vector2 cellSize, Vector2 spacing, int columns)
    {
        GameObject scrollObj = CreateSlicedBox(name, parent, new Color(0.06f, 0.08f, 0.11f, 0.78f), spCard);
        ScrollRect sr = scrollObj.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 36f;

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
        viewport.transform.SetParent(scrollObj.transform, false);
        Stretch(viewport.GetComponent<RectTransform>(), 8f, 8f, 8f, 8f);
        viewport.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.01f);
        viewport.GetComponent<Mask>().showMaskGraphic = false;

        GameObject content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);
        contentOut = content.GetComponent<RectTransform>();
        contentOut.anchorMin = new Vector2(0f, 1f);
        contentOut.anchorMax = new Vector2(1f, 1f);
        contentOut.pivot = new Vector2(0.5f, 1f);
        contentOut.offsetMin = Vector2.zero;
        contentOut.offsetMax = Vector2.zero;

        GridLayoutGroup glg = content.AddComponent<GridLayoutGroup>();
        glg.padding = new RectOffset(14, 14, 14, 14);
        glg.cellSize = cellSize;
        glg.spacing = spacing;
        glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = columns;
        glg.childAlignment = TextAnchor.UpperCenter;

        content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        sr.viewport = viewport.GetComponent<RectTransform>();
        sr.content = contentOut;
        return scrollObj;
    }

    private static Button CreateActionButton(string name, Transform parent, string label, Color bgColor, Vector2 size, TMP_FontAsset font)
    {
        GameObject obj = CreateSlicedBox(name, parent, bgColor, spBtn);
        if (size != Vector2.zero)
            obj.GetComponent<RectTransform>().sizeDelta = size;

        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = obj.GetComponent<Image>();
        AttachClickSound(obj);

        TextMeshProUGUI txt = CreateText("Label", obj.transform, font, label, 20, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 10f, 4f, 10f, 4f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 13;
        txt.fontSizeMax = 21;
        Shadow sh = txt.gameObject.AddComponent<Shadow>();
        sh.effectColor = new Color(0f, 0f, 0f, 0.75f);
        sh.effectDistance = new Vector2(1.5f, -1.5f);
        return btn;
    }

    private static void AttachClickSound(GameObject buttonObj)
    {
        if (clipClick == null) return;
        RunSoundButton rsb = buttonObj.AddComponent<RunSoundButton>();
        rsb.clickSound = clipClick;
    }

    private static GameObject CreateSlicedBox(string name, Transform parent, Color color, Sprite sprite)
    {
        GameObject obj = CreateBox(name, parent, color);
        if (sprite != null)
        {
            Image img = obj.GetComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
        }
        return obj;
    }

    private static GameObject CreateBox(string name, Transform parent, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<Image>().color = color;
        return obj;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, TMP_FontAsset font, string text, float fontSize, Color color, TextAlignmentOptions align, FontStyles style)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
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

    private static void SetLayerRecursively(GameObject obj, int layer)
    {
        if (obj == null) return;
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    private static void SetObjectProp(SerializedObject so, string propName, Object val)
    {
        SerializedProperty prop = so.FindProperty(propName);
        if (prop != null) prop.objectReferenceValue = val;
    }

    internal static void ReimportSprites()
    {
        string[] folders = { "Assets/Resources/UI", "Assets/Resources/ShopIcons" };
        foreach (string folder in folders)
        {
            if (!Directory.Exists(folder)) continue;
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                string fileName = Path.GetFileName(path).ToLowerInvariant();
                Vector4 desiredBorder = Vector4.zero;
                if (fileName == "ui_panel_frame.png") desiredBorder = new Vector4(28, 28, 28, 28);
                else if (fileName == "ui_card_frame.png") desiredBorder = new Vector4(20, 20, 20, 20);
                else if (fileName == "ui_btn_frame.png") desiredBorder = new Vector4(18, 14, 18, 14);
                else if (fileName == "ui_bar_frame.png") desiredBorder = new Vector4(10, 8, 10, 8);

                bool changed = importer.textureType != TextureImporterType.Sprite
                    || importer.spriteImportMode != SpriteImportMode.Single
                    || !importer.alphaIsTransparency
                    || importer.mipmapEnabled
                    || importer.spriteBorder != desiredBorder;

                if (changed || folder == "Assets/Resources/UI")
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.spriteBorder = desiredBorder;
                    importer.SaveAndReimport();
                }
            }
        }
    }
}
