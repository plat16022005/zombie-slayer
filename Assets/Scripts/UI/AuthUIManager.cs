using System;
using System.Collections.Concurrent;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AuthUIManager : MonoBehaviour
{
    private enum StatusKind { Info, Success, Error }

    private static readonly Color ColGoldBtn    = new Color(0.84f, 0.54f, 0.07f, 1f);
    private static readonly Color ColEmerald    = new Color(0.18f, 0.72f, 0.44f, 1f);
    private static readonly Color ColCard       = new Color(0.14f, 0.17f, 0.23f, 1f);
    private static readonly Color ColMuted      = new Color(0.62f, 0.68f, 0.76f, 1f);
    private static readonly Color ColStatusInfo = new Color(0.24f, 0.20f, 0.09f, 0.96f);
    private static readonly Color ColStatusOk   = new Color(0.08f, 0.24f, 0.15f, 0.96f);
    private static readonly Color ColStatusErr  = new Color(0.28f, 0.09f, 0.09f, 0.96f);

    private readonly ConcurrentQueue<Action> _mainThreadActions = new ConcurrentQueue<Action>();

    [Header("--- TABS & FORMS ---")]
    [SerializeField] private GameObject loginFormPanel;
    [SerializeField] private GameObject registerFormPanel;
    [SerializeField] private GameObject forgotFormPanel;
    [SerializeField] private Button loginTabButton;
    [SerializeField] private Button registerTabButton;
    [SerializeField] private Button switchToRegisterButton;
    [SerializeField] private Button switchToLoginButton;
    [SerializeField] private Button forgotPasswordButton;
    [SerializeField] private Button backToLoginFromForgotButton;
    [SerializeField] private TextMeshProUGUI subtitleText;

    [Header("--- LOGIN UI ---")]
    [SerializeField] private TMP_InputField loginEmailInput;
    [SerializeField] private TMP_InputField loginPasswordInput;
    [SerializeField] private Button loginPasswordToggleBtn;
    [SerializeField] private TextMeshProUGUI loginPasswordToggleLabel;
    [SerializeField] private Button loginButton;
    [SerializeField] private TextMeshProUGUI loginButtonLabel;
    [SerializeField] private Button googleLoginButton;
    [SerializeField] private TextMeshProUGUI googleLoginButtonLabel;
    [SerializeField] private Button quickContinueButton;
    [SerializeField] private TextMeshProUGUI quickContinueLabel;

    [Header("--- FORGOT PASSWORD UI ---")]
    [SerializeField] private TMP_InputField forgotEmailInput;
    [SerializeField] private Button sendOtpButton;
    [SerializeField] private TextMeshProUGUI sendOtpButtonLabel;
    [SerializeField] private TMP_InputField forgotOtpInput;
    [SerializeField] private TMP_InputField forgotNewPasswordInput;
    [SerializeField] private TMP_InputField forgotConfirmPasswordInput;
    [SerializeField] private Button confirmResetButton;
    [SerializeField] private TextMeshProUGUI confirmResetButtonLabel;

    [Header("--- REGISTER UI ---")]
    [SerializeField] private TMP_InputField registerEmailInput;
    [SerializeField] private TMP_InputField registerPasswordInput;
    [SerializeField] private TMP_InputField registerConfirmPasswordInput;
    [SerializeField] private Button registerPasswordToggleBtn;
    [SerializeField] private TextMeshProUGUI registerPasswordToggleLabel;
    [SerializeField] private Button registerButton;
    [SerializeField] private TextMeshProUGUI registerButtonLabel;

    [Header("--- INLINE STATUS ---")]
    [SerializeField] private GameObject statusBannerObj;
    [SerializeField] private Image statusBannerBg;
    [SerializeField] private TextMeshProUGUI statusText;

    [Header("--- AUDIO ---")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip successSound;
    [SerializeField] private AudioClip errorSound;

    private AudioSource audioSource;
    private bool isLoginTab = true;
    private bool isBusy = false;
    private bool loginPassVisible = false;
    private bool regPassVisible = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    private void Start()
    {
        BindButton(loginTabButton, () => ShowLoginTab(true));
        BindButton(registerTabButton, () => ShowRegisterTab(true));
        BindButton(switchToRegisterButton, () => ShowRegisterTab(true));
        BindButton(switchToLoginButton, () => ShowLoginTab(true));
        BindButton(forgotPasswordButton, () => ShowForgotPasswordPanel(true));
        BindButton(backToLoginFromForgotButton, () => ShowLoginTab(true));

        BindButton(loginButton, OnLoginClicked);
        BindButton(googleLoginButton, OnGoogleLoginClicked);
        BindButton(registerButton, OnRegisterClicked);
        BindButton(quickContinueButton, OnQuickContinueClicked);
        BindButton(sendOtpButton, OnSendOtpClicked);
        BindButton(confirmResetButton, OnConfirmResetClicked);

        BindButton(loginPasswordToggleBtn, ToggleLoginPasswordVisibility);
        BindButton(registerPasswordToggleBtn, ToggleRegisterPasswordVisibility);

        if (loginEmailInput != null)
            loginEmailInput.onSubmit.AddListener(_ => { if (loginPasswordInput != null) loginPasswordInput.Select(); });
        if (loginPasswordInput != null)
            loginPasswordInput.onSubmit.AddListener(_ => OnLoginClicked());

        if (registerEmailInput != null)
            registerEmailInput.onSubmit.AddListener(_ => { if (registerPasswordInput != null) registerPasswordInput.Select(); });
        if (registerPasswordInput != null)
            registerPasswordInput.onSubmit.AddListener(_ => { if (registerConfirmPasswordInput != null) registerConfirmPasswordInput.Select(); });
        if (registerConfirmPasswordInput != null)
            registerConfirmPasswordInput.onSubmit.AddListener(_ => OnRegisterClicked());

        // Luôn để trống ô đăng nhập khi mở game (không tự điền tài khoản cũ)
        if (loginEmailInput != null) loginEmailInput.text = "";
        if (loginPasswordInput != null) loginPasswordInput.text = "";
        RefreshSavedSessionUI();

        if (AwsAuthManager.Instance != null)
        {
            AwsAuthManager.Instance.OnLoginSuccess.AddListener(OnLoginSuccess);
            AwsAuthManager.Instance.OnLoginFailed.AddListener(OnLoginFailed);
            AwsAuthManager.Instance.OnRegisterSuccess.AddListener(OnRegisterSuccess);
            AwsAuthManager.Instance.OnRegisterFailed.AddListener(OnRegisterFailed);
            AwsAuthManager.Instance.OnForgotPasswordCodeSent.AddListener(OnForgotCodeSent);
            AwsAuthManager.Instance.OnForgotPasswordFailed.AddListener(OnForgotCodeFailed);
            AwsAuthManager.Instance.OnPasswordResetSuccess.AddListener(OnResetPasswordSuccess);
            AwsAuthManager.Instance.OnPasswordResetFailed.AddListener(OnResetPasswordFailed);
            AwsAuthManager.Instance.PreloadOAuthConfig();
            AwsAuthManager.Instance.CheckPendingGoogleCallback();
        }

        ShowLoginTab(clearStatus: true);
    }

    private void OnDestroy()
    {
        if (AwsAuthManager.Instance != null)
        {
            AwsAuthManager.Instance.OnLoginSuccess.RemoveListener(OnLoginSuccess);
            AwsAuthManager.Instance.OnLoginFailed.RemoveListener(OnLoginFailed);
            AwsAuthManager.Instance.OnRegisterSuccess.RemoveListener(OnRegisterSuccess);
            AwsAuthManager.Instance.OnRegisterFailed.RemoveListener(OnRegisterFailed);
            AwsAuthManager.Instance.OnForgotPasswordCodeSent.RemoveListener(OnForgotCodeSent);
            AwsAuthManager.Instance.OnForgotPasswordFailed.RemoveListener(OnForgotCodeFailed);
            AwsAuthManager.Instance.OnPasswordResetSuccess.RemoveListener(OnResetPasswordSuccess);
            AwsAuthManager.Instance.OnPasswordResetFailed.RemoveListener(OnResetPasswordFailed);
        }
    }

    private void Update()
    {
        while (_mainThreadActions.TryDequeue(out var action))
        {
            action?.Invoke();
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            HandleTabNavigation();
        }
    }

    private void HandleTabNavigation()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return;
        GameObject cur = es.currentSelectedGameObject;

        if (isLoginTab)
        {
            if (cur == loginEmailInput?.gameObject)
                FocusInput(loginPasswordInput);
            else if (cur == loginPasswordInput?.gameObject)
                FocusInput(loginEmailInput);
            else
                FocusInput(loginEmailInput);
        }
        else
        {
            if (cur == registerEmailInput?.gameObject)
                FocusInput(registerPasswordInput);
            else if (cur == registerPasswordInput?.gameObject)
                FocusInput(registerConfirmPasswordInput);
            else
                FocusInput(registerEmailInput);
        }
    }

    private static void FocusInput(TMP_InputField field)
    {
        if (field == null) return;
        field.Select();
        field.ActivateInputField();
    }

    private void BindButton(Button btn, Action onClick)
    {
        if (btn == null) return;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() =>
        {
            PlaySound(clickSound);
            onClick?.Invoke();
        });
    }

    // ================= TABS & VISIBILITY =================

    public void ShowLoginTab(bool clearStatus)
    {
        isLoginTab = true;
        if (loginFormPanel != null) loginFormPanel.SetActive(true);
        if (registerFormPanel != null) registerFormPanel.SetActive(false);
        if (forgotFormPanel != null) forgotFormPanel.SetActive(false);

        SetTabVisual(loginTabButton, true, ColGoldBtn);
        SetTabVisual(registerTabButton, false, ColEmerald);

        if (subtitleText != null)
            subtitleText.text = "Chào mừng trở lại! Đăng nhập để tiếp tục chiến đấu.";

        if (clearStatus) ClearStatus();
        RefreshSavedSessionUI();
    }

    public void ShowRegisterTab(bool clearStatus)
    {
        isLoginTab = false;
        if (loginFormPanel != null) loginFormPanel.SetActive(false);
        if (registerFormPanel != null) registerFormPanel.SetActive(true);
        if (forgotFormPanel != null) forgotFormPanel.SetActive(false);

        SetTabVisual(loginTabButton, false, ColGoldBtn);
        SetTabVisual(registerTabButton, true, ColEmerald);

        if (subtitleText != null)
            subtitleText.text = "Tạo tài khoản mới — tiến độ sẽ được lưu tự động.";

        if (clearStatus) ClearStatus();
    }

    public void ShowForgotPasswordPanel(bool clearStatus)
    {
        isLoginTab = false;
        if (loginFormPanel != null) loginFormPanel.SetActive(false);
        if (registerFormPanel != null) registerFormPanel.SetActive(false);
        if (forgotFormPanel != null) forgotFormPanel.SetActive(true);

        SetTabVisual(loginTabButton, false, ColGoldBtn);
        SetTabVisual(registerTabButton, false, ColEmerald);

        if (subtitleText != null)
            subtitleText.text = "Nhập email để nhận mã OTP đặt lại mật khẩu.";

        if (forgotEmailInput != null && loginEmailInput != null && !string.IsNullOrWhiteSpace(loginEmailInput.text))
            forgotEmailInput.text = loginEmailInput.text.Trim();

        if (clearStatus) ClearStatus();
    }

    private static void SetTabVisual(Button btn, bool active, Color activeColor)
    {
        if (btn == null) return;
        Image img = btn.GetComponent<Image>();
        TextMeshProUGUI label = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (img != null) img.color = active ? activeColor : ColCard;
        if (label != null) label.color = active ? Color.white : ColMuted;
    }

    private void ToggleLoginPasswordVisibility()
    {
        loginPassVisible = !loginPassVisible;
        ApplyPasswordVisibility(loginPasswordInput, loginPasswordToggleLabel, loginPassVisible);
    }

    private void ToggleRegisterPasswordVisibility()
    {
        regPassVisible = !regPassVisible;
        ApplyPasswordVisibility(registerPasswordInput, registerPasswordToggleLabel, regPassVisible);
        ApplyPasswordVisibility(registerConfirmPasswordInput, null, regPassVisible);
    }

    private static void ApplyPasswordVisibility(TMP_InputField field, TextMeshProUGUI toggleLabel, bool visible)
    {
        if (field != null)
        {
            field.contentType = visible ? TMP_InputField.ContentType.Standard : TMP_InputField.ContentType.Password;
            field.ForceLabelUpdate();
        }
        if (toggleLabel != null)
            toggleLabel.text = visible ? "ẨN" : "HIỆN";
    }

    private void RefreshSavedSessionUI()
    {
        AwsAuthManager mgr = AwsAuthManager.Instance;
        if (quickContinueButton != null)
        {
            bool hasSession = mgr != null && mgr.IsLoggedIn;
            quickContinueButton.gameObject.SetActive(hasSession);
            if (hasSession && quickContinueLabel != null)
            {
                quickContinueLabel.text = $"TIẾP TỤC ({mgr.CurrentEmail})";
            }
        }
    }

    // ================= ACTIONS =================

    private async void OnQuickContinueClicked()
    {
        if (isBusy || AwsAuthManager.Instance == null || !AwsAuthManager.Instance.IsLoggedIn) return;

        SetBusy(true, "ĐANG VÀO...", "ĐANG VÀO...");
        SetStatus("Đang vào lại trận...", StatusKind.Info);

        if (!string.IsNullOrEmpty(AwsAuthManager.Instance.RefreshToken))
        {
            bool ok = await AwsAuthManager.Instance.TryRefreshTokenAsync();
            if (!ok)
            {
                SetBusy(false, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
                SetStatus("Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại.", StatusKind.Error);
                PlaySound(errorSound);
                if (quickContinueButton != null) quickContinueButton.gameObject.SetActive(false);
                return;
            }
        }

        PlaySound(successSound);
        SceneManager.LoadScene("Loading");
    }

    private void OnLoginClicked()
    {
        if (isBusy) return;
        if (AwsAuthManager.Instance == null)
        {
            SetStatus("Hệ thống đăng nhập chưa sẵn sàng, vui lòng thử lại!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }

        string email = loginEmailInput != null ? loginEmailInput.text.Trim() : "";
        string password = loginPasswordInput != null ? loginPasswordInput.text : "";

        if (!IsValidEmail(email))
        {
            SetStatus("Vui lòng nhập địa chỉ email hợp lệ!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }
        if (string.IsNullOrEmpty(password))
        {
            SetStatus("Mật khẩu không được để trống!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }

        SetBusy(true, "ĐANG ĐĂNG NHẬP...", "TẠO TÀI KHOẢN");
        SetStatus("Đang đăng nhập...", StatusKind.Info);
        AwsAuthManager.Instance.LoginUser(email, password);
    }

    private void OnGoogleLoginClicked()
    {
        if (isBusy) return;
        if (AwsAuthManager.Instance == null)
        {
            SetStatus("Hệ thống đăng nhập chưa sẵn sàng, vui lòng thử lại!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }

        SetBusy(true, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
        if (googleLoginButtonLabel != null) googleLoginButtonLabel.text = "ĐANG MỞ GOOGLE...";
        SetStatus("Đang chuyển tới đăng nhập Google...", StatusKind.Info);
        AwsAuthManager.Instance.StartGoogleLogin();
    }

    private void OnSendOtpClicked()
    {
        if (isBusy || AwsAuthManager.Instance == null) return;
        string email = forgotEmailInput != null ? forgotEmailInput.text.Trim() : "";
        if (!IsValidEmail(email))
        {
            SetStatus("Vui lòng nhập địa chỉ email hợp lệ!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }

        SetBusy(true, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
        if (sendOtpButtonLabel != null) sendOtpButtonLabel.text = "ĐANG GỬI...";
        SetStatus("Đang gửi mã OTP tới email...", StatusKind.Info);
        AwsAuthManager.Instance.RequestForgotPassword(email);
    }

    private void OnConfirmResetClicked()
    {
        if (isBusy || AwsAuthManager.Instance == null) return;
        string email = forgotEmailInput != null ? forgotEmailInput.text.Trim() : "";
        string code = forgotOtpInput != null ? forgotOtpInput.text.Trim() : "";
        string newPass = forgotNewPasswordInput != null ? forgotNewPasswordInput.text : "";
        string confirmPass = forgotConfirmPasswordInput != null ? forgotConfirmPasswordInput.text : "";

        if (!IsValidEmail(email))
        {
            SetStatus("Vui lòng nhập địa chỉ email hợp lệ!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }
        if (string.IsNullOrEmpty(code))
        {
            SetStatus("Vui lòng nhập mã xác thực OTP!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }
        if (newPass.Length < 6)
        {
            SetStatus("Mật khẩu mới phải có ít nhất 6 ký tự!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }
        if (forgotConfirmPasswordInput != null && newPass != confirmPass)
        {
            SetStatus("Mật khẩu xác nhận không khớp!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }

        SetBusy(true, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
        if (confirmResetButtonLabel != null) confirmResetButtonLabel.text = "ĐANG XÁC NHẬN...";
        SetStatus("Đang đặt lại mật khẩu...", StatusKind.Info);
        AwsAuthManager.Instance.ConfirmForgotPassword(email, code, newPass);
    }

    private void OnRegisterClicked()
    {
        if (isBusy) return;
        if (AwsAuthManager.Instance == null)
        {
            SetStatus("Hệ thống đăng nhập chưa sẵn sàng, vui lòng thử lại!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }

        string email = registerEmailInput != null ? registerEmailInput.text.Trim() : "";
        string password = registerPasswordInput != null ? registerPasswordInput.text : "";
        string confirmPass = registerConfirmPasswordInput != null ? registerConfirmPasswordInput.text : "";

        if (!IsValidEmail(email))
        {
            SetStatus("Vui lòng nhập địa chỉ email hợp lệ!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }
        if (password.Length < 6)
        {
            SetStatus("Mật khẩu phải có ít nhất 6 ký tự!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }
        if (registerConfirmPasswordInput != null && password != confirmPass)
        {
            SetStatus("Mật khẩu xác nhận không khớp!", StatusKind.Error);
            PlaySound(errorSound);
            return;
        }

        SetBusy(true, "ĐĂNG NHẬP", "ĐANG TẠO TÀI KHOẢN...");
        SetStatus("Đang tạo tài khoản...", StatusKind.Info);
        AwsAuthManager.Instance.RegisterUser(email, password);
    }

    private static bool IsValidEmail(string email)
    {
        return !string.IsNullOrWhiteSpace(email) && email.Contains("@") && email.Contains(".");
    }

    // ================= AWS CALLBACKS =================

    private void OnLoginSuccess(string msg)
    {
        _mainThreadActions.Enqueue(() =>
        {
            SetStatus(string.IsNullOrEmpty(msg) ? "Đăng nhập thành công!" : msg, StatusKind.Success);
            PlaySound(successSound);
            SceneManager.LoadScene("Loading");
        });
    }

    private void OnLoginFailed(string msg)
    {
        _mainThreadActions.Enqueue(() =>
        {
            SetBusy(false, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
            SetStatus(string.IsNullOrEmpty(msg) ? "Đăng nhập thất bại!" : msg, StatusKind.Error);
            PlaySound(errorSound);
        });
    }

    private void OnRegisterSuccess(string msg)
    {
        _mainThreadActions.Enqueue(() =>
        {
            SetStatus(string.IsNullOrEmpty(msg) ? "Đăng ký thành công!" : msg, StatusKind.Success);
            PlaySound(successSound);
            SceneManager.LoadScene("Loading");
        });
    }

    private void OnRegisterFailed(string msg)
    {
        _mainThreadActions.Enqueue(() =>
        {
            SetBusy(false, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
            SetStatus(string.IsNullOrEmpty(msg) ? "Đăng ký thất bại!" : msg, StatusKind.Error);
            PlaySound(errorSound);
        });
    }

    private void OnForgotCodeSent(string msg)
    {
        _mainThreadActions.Enqueue(() =>
        {
            SetBusy(false, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
            SetStatus(string.IsNullOrEmpty(msg) ? "Đã gửi mã xác thực OTP tới email của bạn!" : msg, StatusKind.Success);
            PlaySound(successSound);
        });
    }

    private void OnForgotCodeFailed(string msg)
    {
        _mainThreadActions.Enqueue(() =>
        {
            SetBusy(false, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
            SetStatus(string.IsNullOrEmpty(msg) ? "Không thể gửi mã OTP!" : msg, StatusKind.Error);
            PlaySound(errorSound);
        });
    }

    private void OnResetPasswordSuccess(string msg)
    {
        _mainThreadActions.Enqueue(() =>
        {
            SetBusy(false, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
            if (forgotEmailInput != null && loginEmailInput != null)
                loginEmailInput.text = forgotEmailInput.text.Trim();
            if (forgotOtpInput != null) forgotOtpInput.text = "";
            if (forgotNewPasswordInput != null) forgotNewPasswordInput.text = "";
            if (forgotConfirmPasswordInput != null) forgotConfirmPasswordInput.text = "";
            ShowLoginTab(clearStatus: false);
            SetStatus(string.IsNullOrEmpty(msg) ? "Đặt lại mật khẩu thành công! Hãy đăng nhập lại." : msg, StatusKind.Success);
            PlaySound(successSound);
        });
    }

    private void OnResetPasswordFailed(string msg)
    {
        _mainThreadActions.Enqueue(() =>
        {
            SetBusy(false, "ĐĂNG NHẬP", "TẠO TÀI KHOẢN");
            SetStatus(string.IsNullOrEmpty(msg) ? "Đặt lại mật khẩu thất bại!" : msg, StatusKind.Error);
            PlaySound(errorSound);
        });
    }

    // ================= HELPERS =================

    private void SetBusy(bool busy, string loginTxt, string registerTxt)
    {
        isBusy = busy;
        if (loginButton != null) loginButton.interactable = !busy;
        if (googleLoginButton != null) googleLoginButton.interactable = !busy;
        if (registerButton != null) registerButton.interactable = !busy;
        if (sendOtpButton != null) sendOtpButton.interactable = !busy;
        if (confirmResetButton != null) confirmResetButton.interactable = !busy;
        if (quickContinueButton != null) quickContinueButton.interactable = !busy;
        if (loginTabButton != null) loginTabButton.interactable = !busy;
        if (registerTabButton != null) registerTabButton.interactable = !busy;
        if (loginButtonLabel != null && !string.IsNullOrEmpty(loginTxt)) loginButtonLabel.text = loginTxt;
        if (registerButtonLabel != null && !string.IsNullOrEmpty(registerTxt)) registerButtonLabel.text = registerTxt;
        if (!busy && googleLoginButtonLabel != null) googleLoginButtonLabel.text = "ĐĂNG NHẬP BẰNG GOOGLE";
        if (!busy && sendOtpButtonLabel != null) sendOtpButtonLabel.text = "GỬI MÃ OTP";
        if (!busy && confirmResetButtonLabel != null) confirmResetButtonLabel.text = "ĐẶT LẠI MẬT KHẨU";
    }

    private void SetStatus(string msg, StatusKind kind)
    {
        if (statusBannerObj != null) statusBannerObj.SetActive(true);
        if (statusBannerBg != null)
        {
            statusBannerBg.color = kind == StatusKind.Success
                ? ColStatusOk
                : (kind == StatusKind.Error ? ColStatusErr : ColStatusInfo);
        }
        if (statusText != null)
        {
            statusText.text = msg;
            statusText.color = kind == StatusKind.Success
                ? new Color(0.45f, 0.96f, 0.65f, 1f)
                : (kind == StatusKind.Error
                    ? new Color(1f, 0.50f, 0.50f, 1f)
                    : new Color(0.98f, 0.80f, 0.30f, 1f));
        }
    }

    private void ClearStatus()
    {
        if (statusText != null) statusText.text = "";
        if (statusBannerObj != null) statusBannerObj.SetActive(false);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }
}
