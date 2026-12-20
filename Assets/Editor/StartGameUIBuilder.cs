using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class StartGameUIBuilder
{
    private static readonly Color ColCardBg     = new Color(0.08f, 0.10f, 0.14f, 0.96f);
    private static readonly Color ColCardInner  = new Color(0.14f, 0.17f, 0.23f, 1f);
    private static readonly Color ColInputBg    = new Color(0.11f, 0.14f, 0.20f, 1f);
    private static readonly Color ColGold       = new Color(0.96f, 0.72f, 0.18f, 1f);
    private static readonly Color ColGoldBtn    = new Color(0.84f, 0.54f, 0.07f, 1f);
    private static readonly Color ColEmerald    = new Color(0.18f, 0.72f, 0.44f, 1f);
    private static readonly Color ColToggleBtn  = new Color(0.20f, 0.25f, 0.33f, 1f);
    private static readonly Color ColMuted      = new Color(0.64f, 0.70f, 0.78f, 1f);
    private static readonly Color ColPlaceholder = new Color(0.45f, 0.51f, 0.60f, 1f);

    private static Sprite spBg;
    private static Sprite spLogo;
    private static Sprite spPanel;
    private static Sprite spCard;
    private static Sprite spBtn;
    private static Sprite spCircle;
    private static TMP_FontAsset font;
    private static AudioClip clipClick;
    private static AudioClip clipSuccess;
    private static AudioClip clipError;

    [MenuItem("Tools/Zombie Slayer/Build Modern StartGame Auth UI")]
    public static void BuildStartGameAuthUI()
    {
        if (!File.Exists("Assets/Scenes/StartGame.unity"))
        {
            Debug.LogError("[StartGameUIBuilder] Could not find Assets/Scenes/StartGame.unity!");
            return;
        }

        LoadAssets();

        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/StartGame.unity", OpenSceneMode.Single);
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[StartGameUIBuilder] No Canvas found in StartGame.unity!");
            return;
        }

        // Ensure proper Canvas scaling
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referencePixelsPerUnit = 100f;
        }

        // Idempotent cleanup of old Canvas children
        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(canvas.transform.GetChild(i).gameObject);
        }

        // 1. Background Key Art (16:9) + soft scrim vignette
        GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgObj.transform.SetParent(canvas.transform, false);
        Stretch(bgObj.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        Image bgImg = bgObj.GetComponent<Image>();
        bgImg.sprite = spBg;
        bgImg.preserveAspect = false;
        bgImg.raycastTarget = false;
        AspectRatioFitter bgFitter = bgObj.AddComponent<AspectRatioFitter>();
        bgFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        bgFitter.aspectRatio = 16f / 9f;

        GameObject scrim = new GameObject("VignetteOverlay", typeof(RectTransform), typeof(Image));
        scrim.transform.SetParent(canvas.transform, false);
        Stretch(scrim.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);
        Image scrimImg = scrim.GetComponent<Image>();
        scrimImg.color = new Color(0.03f, 0.05f, 0.08f, 0.34f);
        scrimImg.raycastTarget = false;

        // 2. Left Hero Showcase (non-blocking)
        GameObject hero = new GameObject("HeroShowcase", typeof(RectTransform));
        hero.transform.SetParent(canvas.transform, false);
        Stretch(hero.GetComponent<RectTransform>(), 0f, 0f, 0f, 0f);

        if (spLogo != null)
        {
            GameObject logoObj = new GameObject("Logo", typeof(RectTransform), typeof(Image));
            logoObj.transform.SetParent(hero.transform, false);
            Image logoImg = logoObj.GetComponent<Image>();
            logoImg.sprite = spLogo;
            logoImg.preserveAspect = true;
            logoImg.raycastTarget = false;
            RectTransform lrt = logoObj.GetComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0f, 1f);
            lrt.anchorMax = new Vector2(0f, 1f);
            lrt.pivot = new Vector2(0f, 1f);
            lrt.anchoredPosition = new Vector2(88f, -56f);
            lrt.sizeDelta = new Vector2(680f, 384f);
        }

        GameObject tagPill = CreateSlicedBox("TaglinePill", hero.transform, new Color(0.06f, 0.09f, 0.13f, 0.92f), spCard);
        tagPill.GetComponent<Image>().raycastTarget = false;
        RectTransform tagRt = tagPill.GetComponent<RectTransform>();
        tagRt.anchorMin = new Vector2(0f, 0f);
        tagRt.anchorMax = new Vector2(0f, 0f);
        tagRt.pivot = new Vector2(0f, 0f);
        tagRt.anchoredPosition = new Vector2(44f, 82f);
        tagRt.sizeDelta = new Vector2(560f, 48f);
        TextMeshProUGUI tagTxt = CreateText("Text", tagPill.transform,
            "SINH TỒN   •   NÂNG CẤP   •   ĐUA TOP TUẦN",
            18, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(tagTxt.rectTransform, 14f, 2f, 14f, 2f);

        GameObject verObj = new GameObject("VersionBadge", typeof(RectTransform));
        verObj.transform.SetParent(hero.transform, false);
        RectTransform vRt = verObj.GetComponent<RectTransform>();
        vRt.anchorMin = new Vector2(0f, 0f);
        vRt.anchorMax = new Vector2(0f, 0f);
        vRt.pivot = new Vector2(0f, 0f);
        vRt.anchoredPosition = new Vector2(48f, 28f);
        vRt.sizeDelta = new Vector2(380f, 36f);

        GameObject dot = new GameObject("LiveDot", typeof(RectTransform), typeof(Image));
        dot.transform.SetParent(verObj.transform, false);
        Image dotImg = dot.GetComponent<Image>();
        if (spCircle != null) dotImg.sprite = spCircle;
        dotImg.color = ColEmerald;
        dotImg.raycastTarget = false;
        RectTransform dRt = dot.GetComponent<RectTransform>();
        dRt.anchorMin = new Vector2(0f, 0.5f);
        dRt.anchorMax = new Vector2(0f, 0.5f);
        dRt.pivot = new Vector2(0f, 0.5f);
        dRt.anchoredPosition = new Vector2(0f, 0f);
        dRt.sizeDelta = new Vector2(14f, 14f);

        TextMeshProUGUI verTxt = CreateText("Text", verObj.transform, "Lưu tiến độ trực tuyến   •   Phiên bản 1.2", 17, new Color(0.86f, 0.90f, 0.95f, 0.92f), TextAlignmentOptions.Left, FontStyles.Bold);
        Stretch(verTxt.rectTransform, 24f, 0f, 0f, 0f);
        AddShadow(verTxt.gameObject, 1.2f);

        // 3. Right Auth Card (clean, balanced, modern tactical panel)
        GameObject card = CreateSlicedBox("AuthCard", canvas.transform, ColCardBg, spPanel);
        AddOutline(card, new Color(ColGold.r, ColGold.g, ColGold.b, 0.85f), 1.8f);
        RectTransform cRt = card.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(1f, 0.5f);
        cRt.anchorMax = new Vector2(1f, 0.5f);
        cRt.pivot = new Vector2(1f, 0.5f);
        cRt.anchoredPosition = new Vector2(-88f, 0f);
        cRt.sizeDelta = new Vector2(660f, 840f);

        // Subtle top gold accent line
        GameObject topAccent = CreateBox("TopAccent", card.transform, ColGold);
        topAccent.GetComponent<Image>().raycastTarget = false;
        RectTransform taRt = topAccent.GetComponent<RectTransform>();
        taRt.anchorMin = new Vector2(0f, 1f);
        taRt.anchorMax = new Vector2(1f, 1f);
        taRt.pivot = new Vector2(0.5f, 1f);
        taRt.anchoredPosition = new Vector2(0f, -6f);
        taRt.sizeDelta = new Vector2(-120f, 4f);

        // Header
        TextMeshProUGUI titleTxt = CreateText("Title", card.transform, "TÀI KHOẢN CHIẾN BINH", 30, ColGold, TextAlignmentOptions.Center, FontStyles.Bold);
        AnchorTopStretch(titleTxt.rectTransform, 34f, -26f, 42f);
        AddShadow(titleTxt.gameObject, 1.4f);

        TextMeshProUGUI subtitleTxt = CreateText("Subtitle", card.transform, "Chào mừng trở lại! Đăng nhập để tiếp tục chiến đấu.", 18, ColMuted, TextAlignmentOptions.Center, FontStyles.Normal);
        AnchorTopStretch(subtitleTxt.rectTransform, 34f, -68f, 28f);

        // Tab Bar
        GameObject tabBar = new GameObject("TabBar", typeof(RectTransform));
        tabBar.transform.SetParent(card.transform, false);
        AnchorTopStretch(tabBar.GetComponent<RectTransform>(), 42f, -112f, 58f);
        HorizontalLayoutGroup tabHlg = tabBar.AddComponent<HorizontalLayoutGroup>();
        tabHlg.spacing = 14f;
        tabHlg.childControlWidth = true;
        tabHlg.childControlHeight = true;
        tabHlg.childForceExpandWidth = true;
        tabHlg.childForceExpandHeight = true;

        Button tabLogin    = CreateButton("TabLogin", tabBar.transform, "ĐĂNG NHẬP", ColGoldBtn, Color.white, 21);
        Button tabRegister = CreateButton("TabRegister", tabBar.transform, "ĐĂNG KÝ", ColCardInner, ColMuted, 21);

        // Inline Status Banner (inactive by default)
        GameObject statusBanner = CreateSlicedBox("StatusBanner", card.transform, new Color(0.28f, 0.09f, 0.09f, 0.96f), spCard);
        AnchorTopStretch(statusBanner.GetComponent<RectTransform>(), 42f, -184f, 54f);
        TextMeshProUGUI statusTxt = CreateText("StatusText", statusBanner.transform, "", 17, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(statusTxt.rectTransform, 14f, 4f, 14f, 4f);
        statusTxt.enableAutoSizing = true;
        statusTxt.fontSizeMin = 13;
        statusTxt.fontSizeMax = 18;
        statusBanner.SetActive(false);

        // ── LOGIN FORM ──
        GameObject loginForm = new GameObject("LoginForm", typeof(RectTransform));
        loginForm.transform.SetParent(card.transform, false);
        Stretch(loginForm.GetComponent<RectTransform>(), 42f, 30f, 42f, 246f);

        CreateFieldLabel("LblEmail", loginForm.transform, "EMAIL", 0f);
        TMP_InputField loginEmail = CreateInputField("LoginEmailInput", loginForm.transform, "Nhập địa chỉ email...", false, TMP_InputField.ContentType.EmailAddress, -26f, 60f, out _);

        CreateFieldLabel("LblPassword", loginForm.transform, "MẬT KHẨU", -104f);
        TMP_InputField loginPass = CreateInputField("LoginPasswordInput", loginForm.transform, "Nhập mật khẩu...", true, TMP_InputField.ContentType.Password, -130f, 60f, out RectTransform loginPassRt);
        Button btnToggleLoginPass = CreateToggleInsideInput("BtnToggleLoginPass", loginPassRt.transform, out TextMeshProUGUI lblToggleLoginPass);

        Button btnForgot = CreateLinkButton("BtnForgotPassword", loginForm.transform, "<color=#5CC2FF>Quên mật khẩu?</color>");
        RectTransform fRt = btnForgot.GetComponent<RectTransform>();
        fRt.anchorMin = new Vector2(1f, 1f);
        fRt.anchorMax = new Vector2(1f, 1f);
        fRt.pivot = new Vector2(1f, 1f);
        fRt.anchoredPosition = new Vector2(0f, -196f);
        fRt.sizeDelta = new Vector2(210f, 34f);

        Button btnLogin = CreateButton("BtnLogin", loginForm.transform, "ĐĂNG NHẬP", ColGoldBtn, Color.white, 24);
        AnchorTopStretch(btnLogin.GetComponent<RectTransform>(), 0f, -242f, 64f);
        TextMeshProUGUI btnLoginLabel = btnLogin.GetComponentInChildren<TextMeshProUGUI>();

        Button btnGoogle = CreateButton("BtnGoogleLogin", loginForm.transform, "ĐĂNG NHẬP BẰNG GOOGLE", new Color(0.16f, 0.38f, 0.72f, 1f), Color.white, 20);
        AnchorTopStretch(btnGoogle.GetComponent<RectTransform>(), 0f, -320f, 58f);
        AddOutline(btnGoogle.gameObject, new Color(0.45f, 0.72f, 1f, 0.55f), 1.2f);
        TextMeshProUGUI btnGoogleLabel = btnGoogle.GetComponentInChildren<TextMeshProUGUI>();

        Button btnQuickContinue = CreateButton("BtnQuickContinue", loginForm.transform, "TIẾP TỤC PHIÊN ĐÃ LƯU", ColEmerald, Color.white, 19);
        AnchorTopStretch(btnQuickContinue.GetComponent<RectTransform>(), 0f, -392f, 54f);
        TextMeshProUGUI btnQuickLabel = btnQuickContinue.GetComponentInChildren<TextMeshProUGUI>();
        btnQuickContinue.gameObject.SetActive(false);

        Button btnSwitchToReg = CreateLinkButton("BtnSwitchToRegister", loginForm.transform,
            "Chưa có tài khoản?  <color=#F5B82E>Đăng ký ngay →</color>");
        AnchorBottomStretch(btnSwitchToReg.GetComponent<RectTransform>(), 0f, 8f, 42f);

        // ── FORGOT PASSWORD FORM ──
        GameObject forgotForm = new GameObject("ForgotForm", typeof(RectTransform));
        forgotForm.transform.SetParent(card.transform, false);
        Stretch(forgotForm.GetComponent<RectTransform>(), 42f, 30f, 42f, 246f);

        CreateFieldLabel("LblForgotEmail", forgotForm.transform, "EMAIL ĐĂNG KÝ", 0f);
        TMP_InputField forgotEmail = CreateInputField("ForgotEmailInput", forgotForm.transform, "Nhập email đã đăng ký...", false, TMP_InputField.ContentType.EmailAddress, -24f, 54f, out _);

        Button btnSendOtp = CreateButton("BtnSendOtp", forgotForm.transform, "GỬI MÃ OTP", ColToggleBtn, Color.white, 18);
        AnchorTopStretch(btnSendOtp.GetComponent<RectTransform>(), 0f, -88f, 46f);
        TextMeshProUGUI btnSendOtpLabel = btnSendOtp.GetComponentInChildren<TextMeshProUGUI>();

        CreateFieldLabel("LblForgotOtp", forgotForm.transform, "MÃ XÁC THỰC OTP", -146f);
        TMP_InputField forgotOtp = CreateInputField("ForgotOtpInput", forgotForm.transform, "Nhập mã OTP 6 số...", false, TMP_InputField.ContentType.IntegerNumber, -170f, 52f, out _);

        CreateFieldLabel("LblForgotNewPass", forgotForm.transform, "MẬT KHẨU MỚI (TỐI THIỂU 6 KÝ TỰ)", -232f);
        TMP_InputField forgotNewPass = CreateInputField("ForgotNewPassInput", forgotForm.transform, "Nhập mật khẩu mới...", false, TMP_InputField.ContentType.Password, -256f, 52f, out _);

        CreateFieldLabel("LblForgotConfirm", forgotForm.transform, "XÁC NHẬN MẬT KHẨU MỚI", -318f);
        TMP_InputField forgotConfirm = CreateInputField("ForgotConfirmInput", forgotForm.transform, "Nhập lại mật khẩu mới...", false, TMP_InputField.ContentType.Password, -342f, 52f, out _);

        Button btnConfirmReset = CreateButton("BtnConfirmReset", forgotForm.transform, "ĐẶT LẠI MẬT KHẨU", ColEmerald, Color.white, 21);
        AnchorTopStretch(btnConfirmReset.GetComponent<RectTransform>(), 0f, -412f, 58f);
        TextMeshProUGUI btnConfirmResetLabel = btnConfirmReset.GetComponentInChildren<TextMeshProUGUI>();

        Button btnBackFromForgot = CreateLinkButton("BtnBackFromForgot", forgotForm.transform,
            "<color=#5CC2FF>← Quay lại đăng nhập</color>");
        AnchorBottomStretch(btnBackFromForgot.GetComponent<RectTransform>(), 0f, 8f, 42f);

        forgotForm.SetActive(false);

        // ── REGISTER FORM ──
        GameObject regForm = new GameObject("RegisterForm", typeof(RectTransform));
        regForm.transform.SetParent(card.transform, false);
        Stretch(regForm.GetComponent<RectTransform>(), 42f, 34f, 42f, 250f);

        CreateFieldLabel("LblRegEmail", regForm.transform, "EMAIL", 0f);
        TMP_InputField regEmail = CreateInputField("RegEmailInput", regForm.transform, "Nhập địa chỉ email...", false, TMP_InputField.ContentType.EmailAddress, -26f, 58f, out _);

        CreateFieldLabel("LblRegPass", regForm.transform, "MẬT KHẨU (TỐI THIỂU 6 KÝ TỰ)", -102f);
        TMP_InputField regPass = CreateInputField("RegPasswordInput", regForm.transform, "Tạo mật khẩu...", true, TMP_InputField.ContentType.Password, -128f, 58f, out RectTransform regPassRt);
        Button btnToggleRegPass = CreateToggleInsideInput("BtnToggleRegPass", regPassRt.transform, out TextMeshProUGUI lblToggleRegPass);

        CreateFieldLabel("LblRegConfirm", regForm.transform, "XÁC NHẬN MẬT KHẨU", -204f);
        TMP_InputField regConfirm = CreateInputField("RegConfirmInput", regForm.transform, "Nhập lại mật khẩu...", false, TMP_InputField.ContentType.Password, -230f, 58f, out _);

        Button btnRegister = CreateButton("BtnRegister", regForm.transform, "TẠO TÀI KHOẢN", ColEmerald, Color.white, 24);
        AnchorTopStretch(btnRegister.GetComponent<RectTransform>(), 0f, -314f, 66f);
        TextMeshProUGUI btnRegLabel = btnRegister.GetComponentInChildren<TextMeshProUGUI>();

        Button btnSwitchToLogin = CreateLinkButton("BtnSwitchToLogin", regForm.transform,
            "<color=#5CC2FF>← Quay lại đăng nhập</color>");
        AnchorBottomStretch(btnSwitchToLogin.GetComponent<RectTransform>(), 0f, 10f, 44f);

        regForm.SetActive(false);

        // Assign Layer 5 (UI) recursively
        SetLayerRecursively(canvas.gameObject, 5);

        // Wire onto AuthUIManager
        AuthUIManager authUI = Object.FindFirstObjectByType<AuthUIManager>(FindObjectsInactive.Include);
        if (authUI == null)
        {
            GameObject go = new GameObject("AuthUIManager");
            authUI = go.AddComponent<AuthUIManager>();
        }

        SerializedObject so = new SerializedObject(authUI);
        SetObj(so, "loginFormPanel", loginForm);
        SetObj(so, "registerFormPanel", regForm);
        SetObj(so, "forgotFormPanel", forgotForm);
        SetObj(so, "loginTabButton", tabLogin);
        SetObj(so, "registerTabButton", tabRegister);
        SetObj(so, "switchToRegisterButton", btnSwitchToReg);
        SetObj(so, "switchToLoginButton", btnSwitchToLogin);
        SetObj(so, "forgotPasswordButton", btnForgot);
        SetObj(so, "backToLoginFromForgotButton", btnBackFromForgot);
        SetObj(so, "subtitleText", subtitleTxt);

        SetObj(so, "loginEmailInput", loginEmail);
        SetObj(so, "loginPasswordInput", loginPass);
        SetObj(so, "loginPasswordToggleBtn", btnToggleLoginPass);
        SetObj(so, "loginPasswordToggleLabel", lblToggleLoginPass);
        SetObj(so, "loginButton", btnLogin);
        SetObj(so, "loginButtonLabel", btnLoginLabel);
        SetObj(so, "googleLoginButton", btnGoogle);
        SetObj(so, "googleLoginButtonLabel", btnGoogleLabel);
        SetObj(so, "quickContinueButton", btnQuickContinue);
        SetObj(so, "quickContinueLabel", btnQuickLabel);

        SetObj(so, "forgotEmailInput", forgotEmail);
        SetObj(so, "sendOtpButton", btnSendOtp);
        SetObj(so, "sendOtpButtonLabel", btnSendOtpLabel);
        SetObj(so, "forgotOtpInput", forgotOtp);
        SetObj(so, "forgotNewPasswordInput", forgotNewPass);
        SetObj(so, "forgotConfirmPasswordInput", forgotConfirm);
        SetObj(so, "confirmResetButton", btnConfirmReset);
        SetObj(so, "confirmResetButtonLabel", btnConfirmResetLabel);

        SetObj(so, "registerEmailInput", regEmail);
        SetObj(so, "registerPasswordInput", regPass);
        SetObj(so, "registerConfirmPasswordInput", regConfirm);
        SetObj(so, "registerPasswordToggleBtn", btnToggleRegPass);
        SetObj(so, "registerPasswordToggleLabel", lblToggleRegPass);
        SetObj(so, "registerButton", btnRegister);
        SetObj(so, "registerButtonLabel", btnRegLabel);

        SetObj(so, "statusBannerObj", statusBanner);
        SetObj(so, "statusBannerBg", statusBanner.GetComponent<Image>());
        SetObj(so, "statusText", statusTxt);

        SetObj(so, "clickSound", clipClick);
        SetObj(so, "successSound", clipSuccess);
        SetObj(so, "errorSound", clipError);
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(authUI);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[StartGameUIBuilder] Built & saved modern StartGame Auth UI successfully!");
    }

    private static void LoadAssets()
    {
        spBg        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/ChatGPT Image 12_45_39 14 thg 7, 2026.png");
        spLogo      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/image-removebg-preview (1).png");
        spPanel     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_panel_frame.png");
        spCard      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_card_frame.png");
        spBtn       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_btn_frame.png");
        spCircle    = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/UI/ui_badge_circle.png");
        font        = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        clipClick   = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/click.wav");
        clipSuccess = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/notification-confirmation-with-echo-smartsound-fx-lower-tone-2-00-01.mp3");
        clipError   = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sound/ui-error-negative-mallets-om-fx-1-00-01.mp3");
    }

    private static void CreateFieldLabel(string name, Transform parent, string text, float topY)
    {
        TextMeshProUGUI lbl = CreateText(name, parent, text, 15, new Color(0.84f, 0.88f, 0.94f, 1f), TextAlignmentOptions.Left, FontStyles.Bold);
        AnchorTopStretch(lbl.rectTransform, 4f, topY, 22f);
    }

    private static TMP_InputField CreateInputField(string name, Transform parent, string placeholderStr, bool reserveRightToggle, TMP_InputField.ContentType contentType, float topY, float height, out RectTransform rtOut)
    {
        GameObject obj = CreateSlicedBox(name, parent, ColInputBg, spCard);
        AddOutline(obj, new Color(0.40f, 0.48f, 0.60f, 0.85f), 1.3f);
        rtOut = obj.GetComponent<RectTransform>();
        AnchorTopStretch(rtOut, 0f, topY, height);

        GameObject textArea = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
        textArea.transform.SetParent(obj.transform, false);
        RectTransform taRt = textArea.GetComponent<RectTransform>();
        Stretch(taRt, 20f, 6f, reserveRightToggle ? 112f : 20f, 6f);

        TextMeshProUGUI ph = CreateText("Placeholder", textArea.transform, placeholderStr, 21, ColPlaceholder, TextAlignmentOptions.Left, FontStyles.Italic);
        Stretch(ph.rectTransform, 0f, 0f, 0f, 0f);
        ph.textWrappingMode = TextWrappingModes.NoWrap;

        TextMeshProUGUI txt = CreateText("Text", textArea.transform, "", 22, Color.white, TextAlignmentOptions.Left, FontStyles.Normal);
        Stretch(txt.rectTransform, 0f, 0f, 0f, 0f);
        txt.textWrappingMode = TextWrappingModes.NoWrap;

        TMP_InputField input = obj.AddComponent<TMP_InputField>();
        input.textViewport = taRt;
        input.textComponent = txt;
        input.placeholder = ph;
        input.fontAsset = font;
        input.pointSize = 22f;
        input.contentType = contentType;
        input.lineType = TMP_InputField.LineType.SingleLine;
        input.caretWidth = 3;
        input.caretColor = ColGold;
        input.customCaretColor = true;
        input.selectionColor = new Color(ColGold.r, ColGold.g, ColGold.b, 0.35f);
        input.targetGraphic = obj.GetComponent<Image>();

        return input;
    }

    private static Button CreateToggleInsideInput(string name, Transform inputTransform, out TextMeshProUGUI labelOut)
    {
        GameObject btnObj = CreateSlicedBox(name, inputTransform, ColToggleBtn, spBtn);
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 0.5f);
        rt.anchorMax = new Vector2(1f, 0.5f);
        rt.pivot = new Vector2(1f, 0.5f);
        rt.anchoredPosition = new Vector2(-10f, 0f);
        rt.sizeDelta = new Vector2(88f, 40f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnObj.GetComponent<Image>();
        AttachClickSound(btnObj);

        labelOut = CreateText("Label", btnObj.transform, "HIỆN", 15, Color.white, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(labelOut.rectTransform, 4f, 2f, 4f, 2f);
        return btn;
    }

    private static Button CreateButton(string name, Transform parent, string label, Color bgColor, Color textColor, float fontSize)
    {
        GameObject obj = CreateSlicedBox(name, parent, bgColor, spBtn);
        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = obj.GetComponent<Image>();
        AttachClickSound(obj);

        TextMeshProUGUI txt = CreateText("Label", obj.transform, label, fontSize, textColor, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 10f, 4f, 10f, 4f);
        txt.enableAutoSizing = true;
        txt.fontSizeMin = 14;
        txt.fontSizeMax = fontSize;
        AddShadow(txt.gameObject, 1.5f);
        return btn;
    }

    private static Button CreateLinkButton(string name, Transform parent, string richLabel)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        Image img = obj.GetComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0f);
        Button btn = obj.GetComponent<Button>();
        btn.targetGraphic = img;
        AttachClickSound(obj);

        TextMeshProUGUI txt = CreateText("Label", obj.transform, richLabel, 19, new Color(0.84f, 0.88f, 0.94f, 1f), TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(txt.rectTransform, 8f, 2f, 8f, 2f);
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

    private static void AddShadow(GameObject obj, float dist)
    {
        Shadow sh = obj.AddComponent<Shadow>();
        sh.effectColor = new Color(0f, 0f, 0f, 0.78f);
        sh.effectDistance = new Vector2(dist, -dist);
    }

    private static void AddOutline(GameObject obj, Color color, float dist)
    {
        Outline ol = obj.AddComponent<Outline>();
        ol.effectColor = color;
        ol.effectDistance = new Vector2(dist, -dist);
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
