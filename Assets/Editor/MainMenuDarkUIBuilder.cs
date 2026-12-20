using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MainMenuDarkUIBuilder
{
    private static readonly Color ColBackdrop      = new Color(0.02f, 0.03f, 0.05f, 0.88f);
    private static readonly Color ColPanel         = new Color(0.08f, 0.10f, 0.14f, 0.97f);
    private static readonly Color ColPanelHeader   = new Color(0.12f, 0.15f, 0.21f, 1f);
    private static readonly Color ColCard          = new Color(0.11f, 0.14f, 0.19f, 0.97f);
    private static readonly Color ColInputBg       = new Color(0.09f, 0.12f, 0.17f, 1f);
    private static readonly Color ColBorder        = new Color(0.32f, 0.38f, 0.48f, 0.90f);
    private static readonly Color ColGold          = new Color(0.96f, 0.72f, 0.18f, 1f);
    private static readonly Color ColGoldBtn       = new Color(0.84f, 0.54f, 0.07f, 1f);
    private static readonly Color ColEmerald       = new Color(0.18f, 0.72f, 0.44f, 1f);
    private static readonly Color ColBlue          = new Color(0.20f, 0.48f, 0.80f, 1f);
    private static readonly Color ColCrimson       = new Color(0.46f, 0.14f, 0.16f, 0.98f);
    private static readonly Color ColDanger        = new Color(0.82f, 0.24f, 0.24f, 1f);
    private static readonly Color ColMuted         = new Color(0.62f, 0.68f, 0.76f, 1f);
    private static readonly Color ColDisabledBtn   = new Color(0.18f, 0.21f, 0.27f, 1f);

    private static Sprite spBg;
    private static Sprite spPanel;
    private static Sprite spCard;
    private static Sprite spBtn;
    private static Sprite spCircle;
    private static Sprite spLeaderboard;
    private static Sprite spShop;
    private static Sprite spQuest;
    private static Sprite spCoin;
    private static Sprite spGift;
    private static Sprite spUpgrade;
    private static Sprite spLock;
    private static Sprite spLogout;
    private static Sprite spSoldier;
    private static Sprite[] spLevelThumbs = new Sprite[3];

    private static AudioClip clipClick;
    private static AudioClip clipSuccess;
    private static AudioClip clipError;
    private static TMP_FontAsset font;

    [MenuItem("Tools/Zombie Slayer/Build Dark MainMenu UI")]
    public static void BuildDarkMainMenuUI()
    {
        Group1SceneUIBuilder.ReimportSprites();
        Group1SceneUIBuilder.LoadSharedAssets();
        LoadAssets();

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.name != "MainMenu")
        {
            if (File.Exists("Assets/Scenes/MainMenu.unity"))
                scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
            else
            {
                Debug.LogError("[MainMenuDarkUIBuilder] Could not find Assets/Scenes/MainMenu.unity!");
                return;
            }
        }

        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[MainMenuDarkUIBuilder] No Canvas found in MainMenu.unity!");
            return;
        }

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referencePixelsPerUnit = 100f;
        }

        MainMenuManager menuMgr = Object.FindFirstObjectByType<MainMenuManager>(FindObjectsInactive.Include);
        UpgradeUIManager upMgr  = Object.FindFirstObjectByType<UpgradeUIManager>(FindObjectsInactive.Include);

        // Idempotent cleanup of old Canvas children
        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(canvas.transform.GetChild(i).gameObject);

        // 1. Background + Dark Vignette
        GameObject bgObj = CreateBox("Background", canvas.transform, Color.white);
        Stretch(bgObj.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.sprite = spBg;
        bgImg.preserveAspect = false;
        bgImg.raycastTarget = false;
        AspectRatioFitter bgFitter = bgObj.AddComponent<AspectRatioFitter>();
        bgFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        bgFitter.aspectRatio = 16f / 9f;

        GameObject scrim = CreateBox("VignetteOverlay", canvas.transform, new Color(0.02f, 0.03f, 0.06f, 0.42f));
        Stretch(scrim.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        scrim.GetComponent<Image>().raycastTarget = false;

        // 2. TopBar (Commander Profile | Center Title | Logout)
        GameObject topBar = new GameObject("TopBar", typeof(RectTransform));
        topBar.transform.SetParent(canvas.transform, false);
        RectTransform tbRt = topBar.GetComponent<RectTransform>();
        tbRt.anchorMin = new Vector2(0f, 1f);
        tbRt.anchorMax = new Vector2(1f, 1f);
        tbRt.pivot = new Vector2(0.5f, 1f);
        tbRt.offsetMin = new Vector2(0f, -122f);
        tbRt.offsetMax = new Vector2(0f, 0f);

        BuildCommanderBar(topBar.transform, out Image profileAvatarImg, out TextMeshProUGUI usernameTxt, out TextMeshProUGUI coinTxt);

        // Center Banner Title
        GameObject titleGrp = new GameObject("CenterBannerTitle", typeof(RectTransform));
        titleGrp.transform.SetParent(topBar.transform, false);
        RectTransform tgRt = titleGrp.GetComponent<RectTransform>();
        tgRt.anchorMin = new Vector2(0.5f, 0.5f);
        tgRt.anchorMax = new Vector2(0.5f, 0.5f);
        tgRt.anchoredPosition = new Vector2(0f, -4f);
        tgRt.sizeDelta = new Vector2(460f, 76f);

        TextMeshProUGUI mainTitle = CreateText("Title", titleGrp.transform, "CĂN CỨ SINH TỒN", 31, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(mainTitle.rectTransform, 0f, 0f, 40f);
        AddShadow(mainTitle.gameObject, 2f);

        TextMeshProUGUI subTitle = CreateText("Sub", titleGrp.transform, "ZOMBIE SLAYER   •   CHIẾN DỊCH", 14, new Color(0.78f, 0.83f, 0.90f, 0.9f), TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorBottomStretch(subTitle.rectTransform, 0f, 6f, 24f);
        AddShadow(subTitle.gameObject, 1.2f);

        // Logout Button
        Button btnLogout = BuildLogoutButton(topBar.transform, menuMgr);

        // 3. Left Command Column (SelectedHeroCard + BtnUpgradeStats)
        GameObject leftCol = new GameObject("LeftCommandColumn", typeof(RectTransform));
        leftCol.transform.SetParent(canvas.transform, false);
        RectTransform lcRt = leftCol.GetComponent<RectTransform>();
        lcRt.anchorMin = new Vector2(0f, 0.5f);
        lcRt.anchorMax = new Vector2(0f, 0.5f);
        lcRt.pivot = new Vector2(0f, 0.5f);
        lcRt.anchoredPosition = new Vector2(28f, 12f);
        lcRt.sizeDelta = new Vector2(320f, 620f);

        BuildSelectedHeroCard(leftCol.transform, out Image heroPortImg, out Image loadoutBadgeImg, out TextMeshProUGUI heroNameTxt, out TextMeshProUGUI heroPerkTxt, out Button btnChangeHero);
        Button btnUpgradeStats = BuildUpgradeStatsCard(leftCol.transform);

        // 4. Center Mission Selector (x: 376..1720, symmetric 28px gap to left & right)
        Transform levelsContent = BuildMissionSelector(canvas.transform);

        // 5. Group1HUD (EventBanner full width bottom + Right Action Dock)
        GameObject hudRoot = new GameObject("Group1HUD", typeof(RectTransform));
        hudRoot.transform.SetParent(canvas.transform, false);
        Stretch(hudRoot.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        BuildEventBanner(hudRoot.transform, out GameObject bannerObj, out TextMeshProUGUI bannerTxt, out GameObject multPill, out TextMeshProUGUI multTxt);
        BuildActionDock(hudRoot.transform, out Button btnLb, out Button btnShop, out Button btnQuest, out GameObject badgeDot);

        // 6. Dark Modals (PanelUpgrade, GetProfile, PanelStatus)
        GameObject panelUpgrade = BuildPanelUpgrade(canvas.transform, upMgr, out TextMeshProUGUI upHeroSummaryDummy);
        if (upHeroSummaryDummy != null) { } // keep warning-free

        // Wire BtnUpgradeStats -> PanelUpgrade.SetActive(true)
        UnityEventTools.AddBoolPersistentListener(btnUpgradeStats.onClick, panelUpgrade.SetActive, true);

        GameObject getProfilePanel = BuildGetProfileModal(canvas.transform, out TMP_InputField nameInput, out Button submitNameBtn);
        GameObject statusPanel     = BuildStatusModal(canvas.transform, out TextMeshProUGUI statusTxt);

        // 7. Group1Modals (Leaderboard, Shop, Quests — topmost)
        GameObject modalsRoot = new GameObject("Group1Modals", typeof(RectTransform));
        modalsRoot.transform.SetParent(canvas.transform, false);
        Stretch(modalsRoot.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        modalsRoot.transform.SetAsLastSibling();

        Group1MainMenuUI ctrl = modalsRoot.AddComponent<Group1MainMenuUI>();
        ctrl.isSceneBuilt = true;
        ctrl.uiFont = font;
        ctrl.eventBannerObj = bannerObj;
        ctrl.eventBannerText = bannerTxt;
        ctrl.eventMultiplierObj = multPill;
        ctrl.eventMultiplierText = multTxt;
        ctrl.btnOpenLeaderboard = btnLb;
        ctrl.btnOpenShop = btnShop;
        ctrl.btnOpenQuests = btnQuest;
        ctrl.questBadgeDot = badgeDot;
        ctrl.selectedHeroPortrait = heroPortImg;
        ctrl.selectedLoadoutBadge = loadoutBadgeImg;
        ctrl.selectedHeroNameText = heroNameTxt;
        ctrl.selectedHeroPerkText = heroPerkTxt;
        ctrl.btnQuickChangeHero = btnChangeHero;
        ctrl.clickSound = clipClick;
        ctrl.successSound = clipSuccess;
        ctrl.errorSound = clipError;

        Group1SceneUIBuilder.BuildLeaderboardModal(modalsRoot.transform, ctrl, font);
        Group1SceneUIBuilder.BuildShopModal(modalsRoot.transform, ctrl, font);
        Group1SceneUIBuilder.BuildQuestsModal(modalsRoot.transform, ctrl, font);

        // Wire MainMenuManager references
        if (menuMgr != null)
        {
            SerializedObject soM = new SerializedObject(menuMgr);
            SetObj(soM, "PanelStatus", statusPanel);
            SetObj(soM, "nameInputPanel", getProfilePanel);
            SetObj(soM, "nameInputField", nameInput);
            SetObj(soM, "submitNameButton", submitNameBtn);
            SetObj(soM, "statusText", statusTxt);
            SetObj(soM, "usernameText", usernameTxt);
            SetObj(soM, "coinText", coinTxt);
            SetObj(soM, "profileAvatarImage", profileAvatarImg);
            SetObj(soM, "levelsContent", levelsContent);
            soM.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(menuMgr);
        }

        // Layer 5 (UI) recursively
        SetLayerRecursively(canvas.gameObject, 5);
        EditorUtility.SetDirty(ctrl);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[MainMenuDarkUIBuilder] Built & saved Dark Zombie-Shooter MainMenu UI successfully!");
    }

    // =========================================================================
    // TOP BAR
    // =========================================================================
    private static void BuildCommanderBar(Transform parent, out Image avatarOut, out TextMeshProUGUI usernameOut, out TextMeshProUGUI coinOut)
    {
        GameObject bar = CreateSlicedBox("Avatar", parent, ColPanel, spCard);
        AddOutline(bar, new Color(ColGold.r, ColGold.g, ColGold.b, 0.78f), 1.5f);
        RectTransform brt = bar.GetComponent<RectTransform>();
        brt.anchorMin = new Vector2(0f, 0.5f);
        brt.anchorMax = new Vector2(0f, 0.5f);
        brt.pivot = new Vector2(0f, 0.5f);
        brt.anchoredPosition = new Vector2(28f, -6f);
        brt.sizeDelta = new Vector2(580f, 92f);

        GameObject portBg = CreateSlicedBox("PortraitFrame", bar.transform, new Color(0.05f, 0.07f, 0.10f, 1f), spCard);
        AddOutline(portBg, ColGold, 1.3f);
        RectTransform pRt = portBg.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0f, 0.5f);
        pRt.anchorMax = new Vector2(0f, 0.5f);
        pRt.pivot = new Vector2(0f, 0.5f);
        pRt.anchoredPosition = new Vector2(10f, 0f);
        pRt.sizeDelta = new Vector2(72f, 72f);

        GameObject avObj = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
        avObj.transform.SetParent(portBg.transform, false);
        avatarOut = avObj.GetComponent<Image>();
        avatarOut.sprite = spSoldier;
        avatarOut.preserveAspect = true;
        avatarOut.raycastTarget = false;
        Stretch(avatarOut.rectTransform, 5f, 5f, 5f, 5f);

        TextMeshProUGUI tag = CreateText("RoleTag", bar.transform, "CHỈ HUY", 12, ColEmerald, TextAlignmentOptions.Left, FontStyles.Bold);
        tag.rectTransform.anchorMin = new Vector2(0f, 1f);
        tag.rectTransform.anchorMax = new Vector2(1f, 1f);
        tag.rectTransform.pivot = new Vector2(0f, 1f);
        tag.rectTransform.anchoredPosition = new Vector2(96f, -14f);
        tag.rectTransform.sizeDelta = new Vector2(-340f, 20f);

        usernameOut = CreateText("UsernameText", bar.transform, "Chiến Binh", 26, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
        usernameOut.rectTransform.anchorMin = new Vector2(0f, 0f);
        usernameOut.rectTransform.anchorMax = new Vector2(1f, 1f);
        usernameOut.rectTransform.offsetMin = new Vector2(96f, 14f);
        usernameOut.rectTransform.offsetMax = new Vector2(-236f, -34f);
        usernameOut.textWrappingMode = TextWrappingModes.NoWrap;
        usernameOut.overflowMode = TextOverflowModes.Ellipsis;

        // Gold Pill
        GameObject goldPill = CreateSlicedBox("Gold", bar.transform, new Color(0.05f, 0.07f, 0.10f, 1f), spCard);
        AddOutline(goldPill, new Color(ColGold.r, ColGold.g, ColGold.b, 0.72f), 1.3f);
        RectTransform gRt = goldPill.GetComponent<RectTransform>();
        gRt.anchorMin = new Vector2(1f, 0.5f);
        gRt.anchorMax = new Vector2(1f, 0.5f);
        gRt.pivot = new Vector2(1f, 0.5f);
        gRt.anchoredPosition = new Vector2(-14f, 0f);
        gRt.sizeDelta = new Vector2(208f, 52f);

        if (spCoin != null)
        {
            GameObject cIc = new GameObject("CoinIcon", typeof(RectTransform), typeof(Image));
            cIc.transform.SetParent(goldPill.transform, false);
            Image cImg = cIc.GetComponent<Image>();
            cImg.sprite = spCoin;
            cImg.preserveAspect = true;
            cImg.raycastTarget = false;
            RectTransform cRt = cIc.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 0.5f);
            cRt.anchorMax = new Vector2(0f, 0.5f);
            cRt.pivot = new Vector2(0f, 0.5f);
            cRt.anchoredPosition = new Vector2(10f, 0f);
            cRt.sizeDelta = new Vector2(36f, 36f);
        }

        coinOut = CreateText("CoinText", goldPill.transform, "1,250", 24, ColGold, TextAlignmentOptions.Right, FontStyles.Bold);
        Stretch(coinOut.rectTransform, 52f, 2f, 16f, 2f);
    }

    private static Button BuildLogoutButton(Transform parent, MainMenuManager menuMgr)
    {
        GameObject obj = CreateSlicedBox("Logout", parent, ColCrimson, spBtn);
        AddOutline(obj, new Color(0.95f, 0.35f, 0.35f, 0.75f), 1.4f);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.pivot = new Vector2(1f, 0.5f);
        rt.anchoredPosition = new Vector2(-28f, -6f);
        rt.sizeDelta = new Vector2(206f, 68f);

        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = obj.GetComponent<Image>();
        AttachClickSound(obj);

        if (menuMgr != null)
            UnityEventTools.AddPersistentListener(btn.onClick, menuMgr.Logout);

        if (spLogout != null)
        {
            GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            ic.transform.SetParent(obj.transform, false);
            Image img = ic.GetComponent<Image>();
            img.sprite = spLogout;
            img.preserveAspect = true;
            img.raycastTarget = false;
            RectTransform irt = ic.GetComponent<RectTransform>();
            irt.anchorMin = new Vector2(0f, 0.5f);
            irt.anchorMax = new Vector2(0f, 0.5f);
            irt.pivot = new Vector2(0f, 0.5f);
            irt.anchoredPosition = new Vector2(12f, 0f);
            irt.sizeDelta = new Vector2(42f, 42f);
        }

        TextMeshProUGUI txt = CreateText("Label", obj.transform, "ĐĂNG XUẤT", 19, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 54f, 4f, 10f, 4f);
        AddShadow(txt.gameObject, 1.4f);
        return btn;
    }

    // =========================================================================
    // LEFT COMMAND COLUMN
    // =========================================================================
    private static void BuildSelectedHeroCard(Transform parent, out Image portraitOut, out Image loadoutBadgeOut, out TextMeshProUGUI nameOut, out TextMeshProUGUI perkOut, out Button changeBtnOut)
    {
        GameObject card = CreateSlicedBox("SelectedHeroCard", parent, ColPanel, spPanel);
        AddOutline(card, new Color(ColEmerald.r, ColEmerald.g, ColEmerald.b, 0.85f), 1.6f);
        AnchorTopStretch(card.GetComponent<RectTransform>(), 0f, 0f, 326f);

        TextMeshProUGUI tag = CreateText("Tag", card.transform, "CHUYÊN MÔN ĐANG DÙNG", 12, ColEmerald, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(tag.rectTransform, 12f, -14f, 22f);

        GameObject portBg = CreateSlicedBox("PortraitBg", card.transform, new Color(0.05f, 0.07f, 0.10f, 1f), spCard);
        AddOutline(portBg, ColGold, 1.5f);
        RectTransform pRt = portBg.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0.5f, 1f);
        pRt.anchorMax = new Vector2(0.5f, 1f);
        pRt.pivot = new Vector2(0.5f, 1f);
        pRt.anchoredPosition = new Vector2(0f, -44f);
        pRt.sizeDelta = new Vector2(118f, 118f);

        GameObject pObj = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
        pObj.transform.SetParent(portBg.transform, false);
        portraitOut = pObj.GetComponent<Image>();
        portraitOut.sprite = spSoldier;
        portraitOut.preserveAspect = true;
        portraitOut.raycastTarget = false;
        Stretch(portraitOut.rectTransform, 8f, 8f, 8f, 8f);

        GameObject lbObj = new GameObject("LoadoutBadge", typeof(RectTransform), typeof(Image));
        lbObj.transform.SetParent(portBg.transform, false);
        loadoutBadgeOut = lbObj.GetComponent<Image>();
        loadoutBadgeOut.preserveAspect = true;
        loadoutBadgeOut.raycastTarget = false;
        RectTransform lbRt = lbObj.GetComponent<RectTransform>();
        lbRt.anchorMin = new Vector2(1f, 0f);
        lbRt.anchorMax = new Vector2(1f, 0f);
        lbRt.pivot = new Vector2(1f, 0f);
        lbRt.anchoredPosition = new Vector2(10f, -10f);
        lbRt.sizeDelta = new Vector2(46f, 46f);
        lbObj.SetActive(false);

        nameOut = CreateText("HeroName", card.transform, "Tiêu Chuẩn", 25, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(nameOut.rectTransform, 16f, -172f, 34f);

        perkOut = CreateText("HeroPerk", card.transform, "Cân bằng mọi chỉ số", 17, ColGold, TextAlignmentOptions.Center, FontStyles.Normal);
        AnchorTopStretch(perkOut.rectTransform, 16f, -208f, 38f);

        changeBtnOut = CreateActionButton("BtnChangeHero", card.transform, "ĐỔI CHUYÊN MÔN", ColBlue, Vector2.zero);
        AnchorBottomStretch(changeBtnOut.GetComponent<RectTransform>(), 20f, 18f, 48f);
    }

    private static Button BuildUpgradeStatsCard(Transform parent)
    {
        GameObject card = CreateSlicedBox("BtnUpgradeStats", parent, new Color(0.10f, 0.12f, 0.17f, 0.97f), spPanel);
        AddOutline(card, new Color(ColGold.r, ColGold.g, ColGold.b, 0.85f), 1.6f);
        AnchorBottomStretch(card.GetComponent<RectTransform>(), 0f, 0f, 274f);

        Button btn = card.AddComponent<Button>();
        btn.targetGraphic = card.GetComponent<Image>();
        AttachClickSound(card);

        if (spUpgrade != null)
        {
            GameObject ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            ic.transform.SetParent(card.transform, false);
            Image img = ic.GetComponent<Image>();
            img.sprite = spUpgrade;
            img.preserveAspect = true;
            img.raycastTarget = false;
            RectTransform irt = ic.GetComponent<RectTransform>();
            irt.anchorMin = new Vector2(0.5f, 1f);
            irt.anchorMax = new Vector2(0.5f, 1f);
            irt.pivot = new Vector2(0.5f, 1f);
            irt.anchoredPosition = new Vector2(0f, -20f);
            irt.sizeDelta = new Vector2(106f, 106f);
        }

        TextMeshProUGUI title = CreateText("Title", card.transform, "NÂNG CẤP CHỈ SỐ", 22, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(title.rectTransform, 14f, -134f, 32f);
        AddShadow(title.gameObject, 1.5f);

        TextMeshProUGUI sub = CreateText("Sub", card.transform, "ATK   •   HP   •   DEF", 16, ColMuted, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(sub.rectTransform, 14f, -168f, 26f);

        GameObject pill = CreateSlicedBox("OpenPill", card.transform, ColGoldBtn, spBtn);
        pill.GetComponent<Image>().raycastTarget = false;
        AnchorBottomStretch(pill.GetComponent<RectTransform>(), 34f, 20f, 44f);
        TextMeshProUGUI pillTxt = CreateText("Label", pill.transform, "MỞ BẢNG", 18, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(pillTxt.rectTransform, 6f, 2f, 6f, 2f);
        AddShadow(pillTxt.gameObject, 1.4f);

        return btn;
    }

    // =========================================================================
    // CENTER MISSION SELECTOR (3 DARK CAMPAIGN CARDS)
    // =========================================================================
    private static Transform BuildMissionSelector(Transform parent)
    {
        GameObject root = new GameObject("SelectLevel", typeof(RectTransform));
        root.transform.SetParent(parent, false);
        RectTransform rt = root.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(376f, -298f);
        rt.offsetMax = new Vector2(-200f, 322f);

        TextMeshProUGUI header = CreateText("HeaderTitle", root.transform, "CHIẾN DỊCH SINH TỒN", 23, ColGold, TextAlignmentOptions.Left, FontStyles.Bold);
        AnchorTopStretch(header.rectTransform, 4f, 0f, 34f);
        AddShadow(header.gameObject, 1.5f);

        GameObject accent = CreateBox("HeaderLine", root.transform, new Color(ColGold.r, ColGold.g, ColGold.b, 0.72f));
        accent.GetComponent<Image>().raycastTarget = false;
        AnchorTopStretch(accent.GetComponent<RectTransform>(), 4f, -38f, 3f);

        GameObject contentObj = new GameObject("LevelsContent", typeof(RectTransform));
        contentObj.transform.SetParent(root.transform, false);
        Stretch(contentObj.GetComponent<RectTransform>(), 0f, 0f, 0f, 54f);
        HorizontalLayoutGroup hlg = contentObj.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 24f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        string[] titles = { "SỐNG SÓT", "TIÊU DIỆT", "ĐẠI CHIẾN BOSS" };
        string[] descs  = {
            "Cầm cự qua đợt càn quét\nđêm đầu tiên",
            "Quét sạch toàn bộ thây ma\nkhu cách ly",
            "Hạ gục trùm đột biến\ntrăng máu"
        };

        for (int i = 0; i < 3; i++)
        {
            int levelNum = i + 1;
            bool isUnlockedPreview = i == 0;

            GameObject cardObj = new GameObject($"Lv{levelNum}", typeof(RectTransform), typeof(Image), typeof(Button));
            cardObj.transform.SetParent(contentObj.transform, false);
            Image hitImg = cardObj.GetComponent<Image>();
            hitImg.color = new Color(1f, 1f, 1f, 0.01f); // raycast target
            Button btn = cardObj.GetComponent<Button>();
            btn.targetGraphic = hitImg;
            AttachClickSound(cardObj);

            // Bg container (MainMenuManager tints all Images inside Bg based on unlock state)
            GameObject bg = CreateSlicedBox("Bg", cardObj.transform, ColPanel, spPanel);
            AddOutline(bg, isUnlockedPreview ? new Color(ColGold.r, ColGold.g, ColGold.b, 0.90f) : ColBorder, isUnlockedPreview ? 2f : 1.5f);
            Stretch(bg.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

            // Mission Thumbnail (top section)
            GameObject thumbMask = CreateSlicedBox("ThumbFrame", bg.transform, new Color(0.06f, 0.08f, 0.11f, 1f), spCard);
            AnchorTopStretch(thumbMask.GetComponent<RectTransform>(), 12f, -12f, 336f);
            thumbMask.AddComponent<Mask>().showMaskGraphic = true;

            if (spLevelThumbs[i] != null)
            {
                GameObject thObj = new GameObject("Thumb", typeof(RectTransform), typeof(Image));
                thObj.transform.SetParent(thumbMask.transform, false);
                Image thImg = thObj.GetComponent<Image>();
                thImg.sprite = spLevelThumbs[i];
                thImg.preserveAspect = false;
                thImg.raycastTarget = false;
                thImg.color = isUnlockedPreview ? Color.white : new Color(0.45f, 0.48f, 0.54f, 1f);
                Stretch(thImg.rectTransform, 0f, 0f, 0f, 0f);
                AspectRatioFitter thFitter = thObj.AddComponent<AspectRatioFitter>();
                thFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                thFitter.aspectRatio = 16f / 9f;
            }

            // Soft bottom shade on thumb for tag legibility
            GameObject tagPill = CreateSlicedBox("MissionTag", cardObj.transform, isUnlockedPreview ? ColGoldBtn : new Color(0.14f, 0.17f, 0.23f, 0.95f), spBtn);
            tagPill.GetComponent<Image>().raycastTarget = false;
            RectTransform tpRt = tagPill.GetComponent<RectTransform>();
            tpRt.anchorMin = new Vector2(0f, 1f);
            tpRt.anchorMax = new Vector2(0f, 1f);
            tpRt.pivot = new Vector2(0f, 1f);
            tpRt.anchoredPosition = new Vector2(24f, -24f);
            tpRt.sizeDelta = new Vector2(118f, 36f);
            TextMeshProUGUI tpTxt = CreateText("Label", tagPill.transform, $"MÀN {levelNum}", 17, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(tpTxt.rectTransform, 4f, 2f, 4f, 2f);
            AddShadow(tpTxt.gameObject, 1.2f);

            // Title & Description (outside Bg so Lock overlay dims art cleanly while text stays crisp)
            TextMeshProUGUI titleTxt = CreateText("MissionTitle", cardObj.transform, titles[i], 27, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
            AnchorTopStretch(titleTxt.rectTransform, 18f, -364f, 38f);
            AddShadow(titleTxt.gameObject, 1.5f);

            TextMeshProUGUI descTxt = CreateText("MissionDesc", cardObj.transform, descs[i], 18, ColMuted, TextAlignmentOptions.Center, FontStyles.Normal);
            AnchorTopStretch(descTxt.rectTransform, 20f, -408f, 58f);

            // StateBadge (MainMenuManager updates color & text dynamically)
            GameObject badge = CreateSlicedBox("StateBadge", cardObj.transform, isUnlockedPreview ? ColGoldBtn : ColDisabledBtn, spBtn);
            badge.GetComponent<Image>().raycastTarget = false;
            AnchorBottomStretch(badge.GetComponent<RectTransform>(), 24f, 20f, 56f);
            TextMeshProUGUI badgeTxt = CreateText("Label", badge.transform, isUnlockedPreview ? "CHIẾN NGAY" : "CHƯA MỞ KHÓA", 20, isUnlockedPreview ? Color.white : ColMuted, TextAlignmentOptions.Center, FontStyles.Bold);
            Stretch(badgeTxt.rectTransform, 10f, 2f, 10f, 2f);
            AddShadow(badgeTxt.gameObject, 1.4f);

            // Lock Overlay (only on locked missions)
            GameObject lockObj = CreateSlicedBox("Lock", cardObj.transform, new Color(0.03f, 0.04f, 0.07f, 0.62f), spPanel);
            Stretch(lockObj.GetComponent<RectTransform>(), 4f, 90f, 4f, 4f);
            lockObj.GetComponent<Image>().raycastTarget = false;

            if (spLock != null)
            {
                GameObject lIc = new GameObject("LockIcon", typeof(RectTransform), typeof(Image));
                lIc.transform.SetParent(lockObj.transform, false);
                Image lImg = lIc.GetComponent<Image>();
                lImg.sprite = spLock;
                lImg.preserveAspect = true;
                lImg.raycastTarget = false;
                RectTransform lRt = lIc.GetComponent<RectTransform>();
                lRt.anchorMin = new Vector2(0.5f, 0.5f);
                lRt.anchorMax = new Vector2(0.5f, 0.5f);
                lRt.anchoredPosition = new Vector2(0f, 56f);
                lRt.sizeDelta = new Vector2(104f, 104f);
            }

            TextMeshProUGUI lTxt = CreateText("LockHint", lockObj.transform, "HOÀN THÀNH MÀN TRƯỚC", 15, new Color(0.92f, 0.78f, 0.45f, 0.96f), TextAlignmentOptions.Center, FontStyles.Bold);
            RectTransform ltRt = lTxt.rectTransform;
            ltRt.anchorMin = new Vector2(0f, 0.5f);
            ltRt.anchorMax = new Vector2(1f, 0.5f);
            ltRt.offsetMin = new Vector2(18f, -34f);
            ltRt.offsetMax = new Vector2(-18f, -2f);
            AddShadow(lTxt.gameObject, 1.4f);

            lockObj.SetActive(!isUnlockedPreview);
        }

        return contentObj.transform;
    }

    // =========================================================================
    // EVENT BANNER & RIGHT ACTION DOCK
    // =========================================================================
    private static void BuildEventBanner(Transform parent, out GameObject bannerObj, out TextMeshProUGUI bannerTxt, out GameObject multPill, out TextMeshProUGUI multTxt)
    {
        bannerObj = CreateSlicedBox("EventBanner", parent, new Color(0.08f, 0.10f, 0.14f, 0.96f), spCard);
        AddOutline(bannerObj, new Color(ColGold.r, ColGold.g, ColGold.b, 0.75f), 1.4f);
        RectTransform bRt = bannerObj.GetComponent<RectTransform>();
        bRt.anchorMin = new Vector2(0f, 0f);
        bRt.anchorMax = new Vector2(1f, 0f);
        bRt.pivot = new Vector2(0.5f, 0f);
        bRt.offsetMin = new Vector2(28f, 20f);
        bRt.offsetMax = new Vector2(-28f, 76f);

        if (spGift != null)
        {
            GameObject gIc = new GameObject("EventIcon", typeof(RectTransform), typeof(Image));
            gIc.transform.SetParent(bannerObj.transform, false);
            Image gImg = gIc.GetComponent<Image>();
            gImg.sprite = spGift;
            gImg.preserveAspect = true;
            gImg.raycastTarget = false;
            RectTransform gRt = gIc.GetComponent<RectTransform>();
            gRt.anchorMin = new Vector2(0f, 0.5f);
            gRt.anchorMax = new Vector2(0f, 0.5f);
            gRt.pivot = new Vector2(0f, 0.5f);
            gRt.anchoredPosition = new Vector2(16f, 0f);
            gRt.sizeDelta = new Vector2(36f, 36f);
        }

        bannerTxt = CreateText("Text", bannerObj.transform,
            "Sự kiện ra mắt: Điểm danh 7 ngày & Đua Top tuần nhận thưởng Vàng!",
            20, ColGold, TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(bannerTxt.rectTransform, 64f, 4f, 152f, 4f);
        bannerTxt.textWrappingMode = TextWrappingModes.NoWrap;
        bannerTxt.overflowMode = TextOverflowModes.Ellipsis;

        multPill = CreateSlicedBox("MultiplierPill", bannerObj.transform, ColEmerald, spBtn);
        RectTransform mpRt = multPill.GetComponent<RectTransform>();
        mpRt.anchorMin = new Vector2(1f, 0.5f);
        mpRt.anchorMax = new Vector2(1f, 0.5f);
        mpRt.pivot = new Vector2(1f, 0.5f);
        mpRt.anchoredPosition = new Vector2(-12f, 0f);
        mpRt.sizeDelta = new Vector2(124f, 36f);
        multTxt = CreateText("MultiplierText", multPill.transform, "SỰ KIỆN", 15, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(multTxt.rectTransform, 6f, 2f, 6f, 2f);
        AddShadow(multTxt.gameObject, 1.2f);
    }

    private static void BuildActionDock(Transform parent, out Button btnLb, out Button btnShop, out Button btnQuest, out GameObject badgeDot)
    {
        GameObject dock = CreateSlicedBox("Group1ActionDock", parent, ColPanel, spPanel);
        AddOutline(dock, ColBorder, 1.6f);
        RectTransform dRt = dock.GetComponent<RectTransform>();
        dRt.anchorMin = new Vector2(1f, 0.5f);
        dRt.anchorMax = new Vector2(1f, 0.5f);
        dRt.pivot = new Vector2(1f, 0.5f);
        dRt.anchoredPosition = new Vector2(-28f, 12f);
        dRt.sizeDelta = new Vector2(144f, 480f);

        VerticalLayoutGroup vlg = dock.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(10, 10, 12, 12);
        vlg.spacing = 12f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        btnLb    = CreateDockButton(dock.transform, "BtnLeaderboard", "BXH", spLeaderboard, ColGold);
        btnShop  = CreateDockButton(dock.transform, "BtnShop", "CỬA HÀNG", spShop, ColBlue);
        btnQuest = CreateDockButton(dock.transform, "BtnQuests", "NHIỆM VỤ", spQuest, ColEmerald);

        badgeDot = new GameObject("BadgeDot", typeof(RectTransform), typeof(Image));
        badgeDot.transform.SetParent(btnQuest.transform, false);
        Image dotImg = badgeDot.GetComponent<Image>();
        if (spCircle != null) dotImg.sprite = spCircle;
        dotImg.color = ColDanger;
        dotImg.raycastTarget = false;
        RectTransform dotRt = badgeDot.GetComponent<RectTransform>();
        dotRt.anchorMin = new Vector2(1f, 1f);
        dotRt.anchorMax = new Vector2(1f, 1f);
        dotRt.pivot = new Vector2(1f, 1f);
        dotRt.anchoredPosition = new Vector2(-6f, -6f);
        dotRt.sizeDelta = new Vector2(28f, 28f);
        TextMeshProUGUI dotTxt = CreateText("Bang", badgeDot.transform, "!", 18, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(dotTxt.rectTransform, 0f, 0f, 0f, 0f);
        badgeDot.SetActive(false);
    }

    // =========================================================================
    // DARK POPUPS (PANELUPGRADE, GETPROFILE, PANELSTATUS)
    // =========================================================================
    private static GameObject BuildPanelUpgrade(Transform parent, UpgradeUIManager upMgr, out TextMeshProUGUI dummy)
    {
        dummy = null;
        GameObject backdrop = CreateBox("PanelUpgrade", parent, ColBackdrop);
        Stretch(backdrop.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        GameObject panel = CreateSlicedBox("Panel", backdrop.transform, ColPanel, spPanel);
        AddOutline(panel, ColGold, 2f);
        RectTransform pRt = panel.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0.5f, 0.5f);
        pRt.anchorMax = new Vector2(0.5f, 0.5f);
        pRt.sizeDelta = new Vector2(1400f, 820f);

        // Header
        GameObject header = CreateSlicedBox("Header", panel.transform, ColPanelHeader, spCard);
        AnchorTopStretch(header.GetComponent<RectTransform>(), 6f, -6f, 80f);

        if (spUpgrade != null)
        {
            GameObject ic = new GameObject("HeaderIcon", typeof(RectTransform), typeof(Image));
            ic.transform.SetParent(header.transform, false);
            Image img = ic.GetComponent<Image>();
            img.sprite = spUpgrade;
            img.preserveAspect = true;
            img.raycastTarget = false;
            RectTransform irt = ic.GetComponent<RectTransform>();
            irt.anchorMin = new Vector2(0f, 0.5f);
            irt.anchorMax = new Vector2(0f, 0.5f);
            irt.pivot = new Vector2(0f, 0.5f);
            irt.anchoredPosition = new Vector2(20f, 0f);
            irt.sizeDelta = new Vector2(56f, 56f);
        }

        TextMeshProUGUI hTitle = CreateText("Title", header.transform, "NÂNG CẤP CHỈ SỐ", 31, ColGold, TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(hTitle.rectTransform, 92f, 0f, 340f, 0f);
        AddShadow(hTitle.gameObject, 1.5f);

        // Gold Pill in header
        GameObject gPill = CreateSlicedBox("GoldPill", header.transform, new Color(0.05f, 0.07f, 0.10f, 1f), spCard);
        AddOutline(gPill, ColGold, 1.4f);
        RectTransform gpRt = gPill.GetComponent<RectTransform>();
        gpRt.anchorMin = new Vector2(1f, 0.5f);
        gpRt.anchorMax = new Vector2(1f, 0.5f);
        gpRt.pivot = new Vector2(1f, 0.5f);
        gpRt.anchoredPosition = new Vector2(-94f, 0f);
        gpRt.sizeDelta = new Vector2(224f, 50f);
        if (spCoin != null)
        {
            GameObject cIc = new GameObject("Coin", typeof(RectTransform), typeof(Image));
            cIc.transform.SetParent(gPill.transform, false);
            Image cImg = cIc.GetComponent<Image>();
            cImg.sprite = spCoin;
            cImg.preserveAspect = true;
            cImg.raycastTarget = false;
            RectTransform cRt = cIc.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0f, 0.5f);
            cRt.anchorMax = new Vector2(0f, 0.5f);
            cRt.pivot = new Vector2(0f, 0.5f);
            cRt.anchoredPosition = new Vector2(10f, 0f);
            cRt.sizeDelta = new Vector2(34f, 34f);
        }
        TextMeshProUGUI goldTxt = CreateText("GoldValue", gPill.transform, "1,250", 24, ColGold, TextAlignmentOptions.Right, FontStyles.Bold);
        Stretch(goldTxt.rectTransform, 50f, 2f, 16f, 2f);

        Button btnClose = CreateActionButton("BtnClose", header.transform, "X", ColDanger, new Vector2(58f, 52f));
        RectTransform clRt = btnClose.GetComponent<RectTransform>();
        clRt.anchorMin = new Vector2(1f, 0.5f);
        clRt.anchorMax = new Vector2(1f, 0.5f);
        clRt.pivot = new Vector2(1f, 0.5f);
        clRt.anchoredPosition = new Vector2(-16f, 0f);
        UnityEventTools.AddBoolPersistentListener(btnClose.onClick, backdrop.SetActive, false);

        // Left Summary Card
        GameObject leftCard = CreateSlicedBox("SummaryCard", panel.transform, ColCard, spCard);
        AddOutline(leftCard, ColBorder, 1.4f);
        RectTransform lcRt = leftCard.GetComponent<RectTransform>();
        lcRt.anchorMin = new Vector2(0f, 0f);
        lcRt.anchorMax = new Vector2(0f, 1f);
        lcRt.offsetMin = new Vector2(28f, 28f);
        lcRt.offsetMax = new Vector2(448f, -110f);

        GameObject pFrame = CreateSlicedBox("PortraitFrame", leftCard.transform, new Color(0.05f, 0.07f, 0.10f, 1f), spCard);
        AddOutline(pFrame, ColGold, 1.5f);
        RectTransform pfRt = pFrame.GetComponent<RectTransform>();
        pfRt.anchorMin = new Vector2(0.5f, 1f);
        pfRt.anchorMax = new Vector2(0.5f, 1f);
        pfRt.pivot = new Vector2(0.5f, 1f);
        pfRt.anchoredPosition = new Vector2(0f, -34f);
        pfRt.sizeDelta = new Vector2(180f, 180f);
        GameObject pObj = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
        pObj.transform.SetParent(pFrame.transform, false);
        Image pImg = pObj.GetComponent<Image>();
        pImg.sprite = spSoldier;
        pImg.preserveAspect = true;
        pImg.raycastTarget = false;
        Stretch(pImg.rectTransform, 14f, 14f, 14f, 14f);

        TextMeshProUGUI sumHdr = CreateText("SummaryHeader", leftCard.transform, "CHỈ SỐ HIỆN TẠI", 20, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(sumHdr.rectTransform, 20f, -242f, 32f);

        TextMeshProUGUI baseAtkTxt = CreateBaseStatRow(leftCard.transform, "SÁT THƯƠNG (ATK)", "10", new Color(1f, 0.48f, 0.42f, 1f), -298f);
        TextMeshProUGUI baseHpTxt  = CreateBaseStatRow(leftCard.transform, "MÁU TỐI ĐA (HP)", "100", ColEmerald, -384f);
        TextMeshProUGUI baseDefTxt = CreateBaseStatRow(leftCard.transform, "PHÒNG THỦ (DEF)", "5", new Color(0.42f, 0.76f, 1f, 1f), -470f);

        // Right Upgrade Controls
        GameObject rightCard = CreateSlicedBox("ControlsCard", panel.transform, ColCard, spCard);
        AddOutline(rightCard, ColBorder, 1.4f);
        RectTransform rcRt = rightCard.GetComponent<RectTransform>();
        rcRt.anchorMin = new Vector2(0f, 0f);
        rcRt.anchorMax = new Vector2(1f, 1f);
        rcRt.offsetMin = new Vector2(474f, 28f);
        rcRt.offsetMax = new Vector2(-28f, -110f);

        TextMeshProUGUI newAtkTxt = CreateUpgradeStatRow(rightCard.transform, "SÁT THƯƠNG (ATK)", new Color(1f, 0.48f, 0.42f, 1f), -34f,
            out Button decAtk, out Button incAtk);
        TextMeshProUGUI newHpTxt  = CreateUpgradeStatRow(rightCard.transform, "MÁU TỐI ĐA (HP)", ColEmerald, -146f,
            out Button decHp, out Button incHp);
        TextMeshProUGUI newDefTxt = CreateUpgradeStatRow(rightCard.transform, "PHÒNG THỦ (DEF)", new Color(0.42f, 0.76f, 1f, 1f), -258f,
            out Button decDef, out Button incDef);

        // Cost Summary Strip
        GameObject costStrip = CreateSlicedBox("CostSummary", rightCard.transform, new Color(0.06f, 0.08f, 0.12f, 1f), spCard);
        AddOutline(costStrip, ColBorder, 1.2f);
        AnchorTopStretch(costStrip.GetComponent<RectTransform>(), 32f, -384f, 88f);

        CreateText("PtsLbl", costStrip.transform, "ĐIỂM CỘNG", 15, ColMuted, TextAlignmentOptions.Left, FontStyles.Bold).rectTransform.SetAnchorPos(24f, -14f, 200f, 24f);
        TextMeshProUGUI totalPtsTxt = CreateText("TotalPoints", costStrip.transform, "0", 30, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
        totalPtsTxt.rectTransform.SetAnchorPos(24f, -38f, 200f, 38f);

        CreateText("CostLbl", costStrip.transform, "CHI PHÍ VÀNG", 15, ColMuted, TextAlignmentOptions.Center, FontStyles.Bold).rectTransform.SetAnchorPos(240f, -14f, 260f, 24f);
        TextMeshProUGUI totalCostTxt = CreateText("TotalCost", costStrip.transform, "-0", 30, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        totalCostTxt.rectTransform.SetAnchorPos(240f, -38f, 260f, 38f);

        Button btnReset = CreateActionButton("BtnReset", costStrip.transform, "ĐẶT LẠI", ColDisabledBtn, new Vector2(168f, 52f));
        RectTransform brRt = btnReset.GetComponent<RectTransform>();
        brRt.anchorMin = new Vector2(1f, 0.5f);
        brRt.anchorMax = new Vector2(1f, 0.5f);
        brRt.pivot = new Vector2(1f, 0.5f);
        brRt.anchoredPosition = new Vector2(-20f, 0f);

        // Warning / Feedback text
        TextMeshProUGUI warnTxt = CreateText("WarningText", rightCard.transform, "", 20, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(warnTxt.rectTransform, 32f, -490f, 44f);

        // Confirm Upgrade Button
        Button btnConfirm = CreateActionButton("BtnConfirm", rightCard.transform, "XÁC NHẬN NÂNG CẤP", ColEmerald, Vector2.zero);
        AnchorBottomStretch(btnConfirm.GetComponent<RectTransform>(), 32f, 32f, 76f);

        // Wire UpgradeUIManager fields & persistent listeners
        if (upMgr != null)
        {
            UnityEventTools.AddPersistentListener(decAtk.onClick, upMgr.DecreaseAttack);
            UnityEventTools.AddPersistentListener(incAtk.onClick, upMgr.IncreaseAttack);
            UnityEventTools.AddPersistentListener(decHp.onClick, upMgr.DecreaseHp);
            UnityEventTools.AddPersistentListener(incHp.onClick, upMgr.IncreaseHp);
            UnityEventTools.AddPersistentListener(decDef.onClick, upMgr.DecreaseDefend);
            UnityEventTools.AddPersistentListener(incDef.onClick, upMgr.IncreaseDefend);
            UnityEventTools.AddPersistentListener(btnReset.onClick, upMgr.ResetPoints);
            UnityEventTools.AddPersistentListener(btnConfirm.onClick, upMgr.ConfirmUpgrade);

            SerializedObject soU = new SerializedObject(upMgr);
            SetObj(soU, "upgradePanel", backdrop);
            SetObj(soU, "successSound", clipSuccess);
            SetObj(soU, "errorSound", clipError);
            SetObj(soU, "goldText", goldTxt);
            SetObj(soU, "baseAttackText", baseAtkTxt);
            SetObj(soU, "baseHpText", baseHpTxt);
            SetObj(soU, "baseDefendText", baseDefTxt);
            SetObj(soU, "newAttackText", newAtkTxt);
            SetObj(soU, "newHpText", newHpTxt);
            SetObj(soU, "newDefendText", newDefTxt);
            SetObj(soU, "totalPointsText", totalPtsTxt);
            SetObj(soU, "totalCostText", totalCostTxt);
            SetObj(soU, "warningText", warnTxt);
            soU.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(upMgr);
        }

        backdrop.SetActive(false);
        return backdrop;
    }

    private static TextMeshProUGUI CreateBaseStatRow(Transform parent, string label, string sampleVal, Color accent, float topY)
    {
        GameObject row = CreateSlicedBox("Base_" + label, parent, new Color(0.06f, 0.08f, 0.11f, 1f), spCard);
        AddOutline(row, new Color(accent.r, accent.g, accent.b, 0.5f), 1.2f);
        AnchorTopStretch(row.GetComponent<RectTransform>(), 24f, topY, 68f);

        TextMeshProUGUI lbl = CreateText("Label", row.transform, label, 16, ColMuted, TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(lbl.rectTransform, 18f, 2f, 120f, 2f);

        TextMeshProUGUI val = CreateText("Value", row.transform, sampleVal, 28, accent, TextAlignmentOptions.Right, FontStyles.Bold);
        Stretch(val.rectTransform, 180f, 2f, 20f, 2f);
        return val;
    }

    private static TextMeshProUGUI CreateUpgradeStatRow(Transform parent, string label, Color accent, float topY, out Button btnDec, out Button btnInc)
    {
        GameObject row = CreateSlicedBox("Up_" + label, parent, new Color(0.07f, 0.09f, 0.13f, 1f), spCard);
        AddOutline(row, new Color(accent.r, accent.g, accent.b, 0.5f), 1.2f);
        AnchorTopStretch(row.GetComponent<RectTransform>(), 32f, topY, 92f);

        TextMeshProUGUI lbl = CreateText("Label", row.transform, label, 22, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(lbl.rectTransform, 26f, 2f, 380f, 2f);

        btnDec = CreateActionButton("BtnMinus", row.transform, "−", ColCrimson, new Vector2(68f, 58f));
        RectTransform dRt = btnDec.GetComponent<RectTransform>();
        dRt.anchorMin = new Vector2(1f, 0.5f);
        dRt.anchorMax = new Vector2(1f, 0.5f);
        dRt.pivot = new Vector2(1f, 0.5f);
        dRt.anchoredPosition = new Vector2(-288f, 0f);

        GameObject valBox = CreateSlicedBox("ValBox", row.transform, ColInputBg, spCard);
        RectTransform vRt = valBox.GetComponent<RectTransform>();
        vRt.anchorMin = new Vector2(1f, 0.5f);
        vRt.anchorMax = new Vector2(1f, 0.5f);
        vRt.pivot = new Vector2(1f, 0.5f);
        vRt.anchoredPosition = new Vector2(-106f, 0f);
        vRt.sizeDelta = new Vector2(166f, 58f);

        TextMeshProUGUI valTxt = CreateText("NewValue", valBox.transform, "0", 28, accent, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(valTxt.rectTransform, 6f, 2f, 6f, 2f);

        btnInc = CreateActionButton("BtnPlus", row.transform, "+", ColEmerald, new Vector2(68f, 58f));
        RectTransform iRt = btnInc.GetComponent<RectTransform>();
        iRt.anchorMin = new Vector2(1f, 0.5f);
        iRt.anchorMax = new Vector2(1f, 0.5f);
        iRt.pivot = new Vector2(1f, 0.5f);
        iRt.anchoredPosition = new Vector2(-24f, 0f);

        return valTxt;
    }

    private static GameObject BuildGetProfileModal(Transform parent, out TMP_InputField inputOut, out Button submitOut)
    {
        GameObject backdrop = CreateBox("GetProfile", parent, ColBackdrop);
        Stretch(backdrop.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        GameObject panel = CreateSlicedBox("Panel", backdrop.transform, ColPanel, spPanel);
        AddOutline(panel, ColGold, 2f);
        RectTransform pRt = panel.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0.5f, 0.5f);
        pRt.anchorMax = new Vector2(0.5f, 0.5f);
        pRt.sizeDelta = new Vector2(780f, 440f);

        TextMeshProUGUI title = CreateText("Title", panel.transform, "TẠO HỒ SƠ CHIẾN BINH", 30, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(title.rectTransform, 32f, -38f, 44f);
        AddShadow(title.gameObject, 1.4f);

        TextMeshProUGUI desc = CreateText("Desc", panel.transform, "Nhập tên nhân vật của bạn (3–15 ký tự, chỉ chữ & số không dấu)", 19, ColMuted, TextAlignmentOptions.Center, FontStyles.Normal);
        AnchorTopStretch(desc.rectTransform, 36f, -94f, 46f);

        // Input field
        GameObject inpObj = CreateSlicedBox("NameInput", panel.transform, ColInputBg, spCard);
        AddOutline(inpObj, new Color(0.42f, 0.50f, 0.62f, 0.9f), 1.4f);
        AnchorTopStretch(inpObj.GetComponent<RectTransform>(), 56f, -172f, 70f);

        GameObject textArea = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
        textArea.transform.SetParent(inpObj.transform, false);
        RectTransform taRt = textArea.GetComponent<RectTransform>();
        Stretch(taRt, 20f, 6f, 20f, 6f);

        TextMeshProUGUI ph = CreateText("Placeholder", textArea.transform, "Ví dụ: SlayerVN...", 23, new Color(0.46f, 0.52f, 0.62f, 1f), TextAlignmentOptions.Left, FontStyles.Italic);
        Stretch(ph.rectTransform, 0f, 0f, 0f, 0f);
        TextMeshProUGUI txt = CreateText("Text", textArea.transform, "", 24, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(txt.rectTransform, 0f, 0f, 0f, 0f);

        inputOut = inpObj.AddComponent<TMP_InputField>();
        inputOut.textViewport = taRt;
        inputOut.textComponent = txt;
        inputOut.placeholder = ph;
        inputOut.fontAsset = font;
        inputOut.pointSize = 24f;
        inputOut.characterLimit = 15;
        inputOut.caretWidth = 3;
        inputOut.caretColor = ColGold;
        inputOut.customCaretColor = true;
        inputOut.targetGraphic = inpObj.GetComponent<Image>();

        submitOut = CreateActionButton("BtnSubmitName", panel.transform, "BẮT ĐẦU CHIẾN ĐẤU", ColGoldBtn, Vector2.zero);
        AnchorBottomStretch(submitOut.GetComponent<RectTransform>(), 56f, 44f, 68f);

        backdrop.SetActive(false);
        return backdrop;
    }

    private static GameObject BuildStatusModal(Transform parent, out TextMeshProUGUI statusTxtOut)
    {
        GameObject backdrop = CreateBox("PanelStatus", parent, ColBackdrop);
        Stretch(backdrop.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        GameObject panel = CreateSlicedBox("Panel", backdrop.transform, ColPanel, spPanel);
        AddOutline(panel, ColGold, 2f);
        RectTransform pRt = panel.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0.5f, 0.5f);
        pRt.anchorMax = new Vector2(0.5f, 0.5f);
        pRt.sizeDelta = new Vector2(680f, 340f);

        TextMeshProUGUI title = CreateText("Title", panel.transform, "THÔNG BÁO", 26, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(title.rectTransform, 28f, -28f, 38f);

        statusTxtOut = CreateText("StatusText", panel.transform, "Đang xử lý...", 22, Color.white, TextAlignmentOptions.Center, FontStyles.Normal);
        Stretch(statusTxtOut.rectTransform, 40f, 108f, 40f, 84f);

        Button btnClose = CreateActionButton("BtnClose", panel.transform, "ĐÓNG", ColBlue, new Vector2(220f, 56f));
        RectTransform cRt = btnClose.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0f);
        cRt.anchorMax = new Vector2(0.5f, 0f);
        cRt.pivot = new Vector2(0.5f, 0f);
        cRt.anchoredPosition = new Vector2(0f, 28f);
        UnityEventTools.AddBoolPersistentListener(btnClose.onClick, backdrop.SetActive, false);

        backdrop.SetActive(false);
        return backdrop;
    }

    // =========================================================================
    // HELPERS
    // =========================================================================
    private static void LoadAssets()
    {
        spBg          = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/mainmenu_bg.png");
        spPanel       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_panel_frame.png");
        spCard        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_card_frame.png");
        spBtn         = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_btn_frame.png");
        spCircle      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_badge_circle.png");
        spLeaderboard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_leaderboard.png");
        spShop        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_shop.png");
        spQuest       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_quest.png");
        spCoin        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_gold_coin.png");
        spGift        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_gift.png");
        spUpgrade     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_upgrade.png");
        spLock        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_lock.png");
        spLogout      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/icon_logout.png");
        spSoldier     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/soldier_avatar.png");

        spLevelThumbs[0] = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/level_1_thumb.png");
        spLevelThumbs[1] = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/level_2_thumb.png");
        spLevelThumbs[2] = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/level_3_thumb.png");

        font        = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        clipClick   = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/click.wav");
        clipSuccess = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/notification-confirmation-with-echo-smartsound-fx-lower-tone-2-00-01.mp3");
        clipError   = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/ui-error-negative-mallets-om-fx-1-00-01.mp3");
    }

    private static Button CreateDockButton(Transform parent, string name, string label, Sprite icon, Color accent)
    {
        GameObject obj = CreateSlicedBox(name, parent, ColCard, spBtn);
        AddOutline(obj, accent, 1.8f);
        obj.GetComponent<RectTransform>().sizeDelta = new Vector2(124f, 144f);
        obj.AddComponent<LayoutElement>().preferredHeight = 144f;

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
            irt.anchoredPosition = new Vector2(0f, -14f);
            irt.sizeDelta = new Vector2(80f, 80f);
        }

        TextMeshProUGUI txt = CreateText("Label", obj.transform, label, 18, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorBottomStretch(txt.rectTransform, 6f, 10f, 30f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 12;
        txt.fontSizeMax = 18;
        AddShadow(txt.gameObject, 1.2f);
        return btn;
    }

    private static Button CreateActionButton(string name, Transform parent, string label, Color bgColor, Vector2 size)
    {
        GameObject obj = CreateSlicedBox(name, parent, bgColor, spBtn);
        if (size != Vector2.zero)
            obj.GetComponent<RectTransform>().sizeDelta = size;

        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = obj.GetComponent<Image>();
        AttachClickSound(obj);

        TextMeshProUGUI txt = CreateText("Label", obj.transform, label, 21, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 10f, 4f, 10f, 4f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 14;
        txt.fontSizeMax = 22;
        AddShadow(txt.gameObject, 1.4f);
        return btn;
    }

    private static void AttachClickSound(GameObject obj)
    {
        if (clipClick == null) return;
        RunSoundButton rsb = obj.AddComponent<RunSoundButton>();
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

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize, Color color, TextAlignmentOptions align, FontStyles style)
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

    private static void AddShadow(GameObject obj, float dist)
    {
        Shadow sh = obj.AddComponent<Shadow>();
        sh.effectColor = new Color(0f, 0f, 0f, 0.78f);
        sh.effectDistance = new Vector2(dist, -dist);
    }

    private static void Stretch(RectTransform rt, float left, float bottom, float right, float top)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
    }

    private static void AnchorTopStretch(RectTransform rt, float marginX, float topY, float height)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(marginX, topY - height);
        rt.offsetMax = new Vector2(-marginX, topY);
    }

    private static void AnchorBottomStretch(RectTransform rt, float marginX, float bottomY, float height)
    {
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.offsetMin = new Vector2(marginX, bottomY);
        rt.offsetMax = new Vector2(-marginX, bottomY + height);
    }

    private static void SetAnchorPos(this RectTransform rt, float left, float topY, float width, float height)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(left, topY);
        rt.sizeDelta = new Vector2(width, height);
    }

    private static void SetLayerRecursively(GameObject obj, int layer)
    {
        if (obj == null) return;
        obj.layer = layer;
        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    private static void SetObj(SerializedObject so, string propName, Object val)
    {
        SerializedProperty prop = so.FindProperty(propName);
        if (prop != null) prop.objectReferenceValue = val;
    }
}
