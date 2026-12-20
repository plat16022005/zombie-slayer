using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class AwsAuthManager : MonoBehaviour
{
    public static AwsAuthManager Instance { get; private set; }

    private const string PREF_USER_ID = "AWS_USER_ID";
    private const string PREF_EMAIL = "AWS_EMAIL";
    private const string PREF_ID_TOKEN = "AWS_ID_TOKEN";
    private const string PREF_ACCESS_TOKEN = "AWS_ACCESS_TOKEN";
    private const string PREF_REFRESH_TOKEN = "AWS_REFRESH_TOKEN";

    [Header("AWS Settings")]
    [SerializeField] private string apiBaseUrl = "https://jquukmqknb.execute-api.ap-southeast-1.amazonaws.com";
    [SerializeField] private AwsConfig awsConfig;
    [SerializeField] private bool rememberSession = false;

    [Header("Events (Kéo UI Text/Cửa sổ thông báo vào đây)")]
    public UnityEvent<string> OnLoginSuccess;
    public UnityEvent<string> OnLoginFailed;
    public UnityEvent<string> OnRegisterSuccess;
    public UnityEvent<string> OnRegisterFailed;
    public UnityEvent<string> OnForgotPasswordCodeSent;
    public UnityEvent<string> OnForgotPasswordFailed;
    public UnityEvent<string> OnPasswordResetSuccess;
    public UnityEvent<string> OnPasswordResetFailed;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void ZS_StartOAuthPopup(string targetGo, string url, string state, string verifier, string redirectUri);

    [DllImport("__Internal")]
    private static extern string ZS_ConsumePendingOAuth();

    [DllImport("__Internal")]
    private static extern void ZS_SilentCognitoLogout(string logoutUrl);
#endif

    private OAuthConfigResponse cachedOAuthConfig;
    private bool isLoadingOAuthConfig = false;

    public string CurrentUserId { get; private set; } = "";
    public string CurrentEmail { get; private set; } = "";
    public string IdToken { get; private set; } = "";
    public string AccessToken { get; private set; } = "";
    public string RefreshToken { get; private set; } = "";

    public bool IsLoggedIn => !string.IsNullOrEmpty(IdToken) && !string.IsNullOrEmpty(CurrentUserId);

    public string ApiBaseUrl
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(apiBaseUrl))
                return apiBaseUrl.Trim().TrimEnd('/');

            if (awsConfig == null)
                awsConfig = Resources.Load<AwsConfig>("AwsConfig");

            if (awsConfig != null && !string.IsNullOrWhiteSpace(awsConfig.apiBaseUrl))
                return awsConfig.apiBaseUrl.Trim().TrimEnd('/');

            return "";
        }
    }

    public int RequestTimeoutSeconds => awsConfig != null && awsConfig.requestTimeoutSeconds > 0
        ? awsConfig.requestTimeoutSeconds
        : 15;

    private Task<bool> activeRefreshTask;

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
            return;
        }

        if (awsConfig == null)
            awsConfig = Resources.Load<AwsConfig>("AwsConfig");

        if (rememberSession)
            LoadSavedSession();
        else
            ClearSession();

        PreloadOAuthConfig();
    }

    public async void RegisterUser(string email, string password)
    {
        email = (email ?? "").Trim();
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            OnRegisterFailed?.Invoke("Email hoặc mật khẩu không được để trống!");
            return;
        }

        if (password.Length < 6)
        {
            OnRegisterFailed?.Invoke("Mật khẩu phải có ít nhất 6 ký tự!");
            return;
        }

        Debug.Log($"[AWS] Đang đăng ký tài khoản với email: {email}");
        var result = await AwsApiClient.PostAsync<AuthResponse>(
            "/auth/register",
            new AuthRequest { email = email, password = password },
            requiresAuth: false
        );

        if (result.Success && result.Data != null && !string.IsNullOrEmpty(result.Data.idToken))
        {
            SaveSession(result.Data);
            Debug.Log($"[AWS] Đăng ký thành công UID: {CurrentUserId}");
            OnRegisterSuccess?.Invoke(string.IsNullOrEmpty(result.Data.message) ? "Đăng ký thành công!" : result.Data.message);
        }
        else
        {
            string msg = string.IsNullOrEmpty(result.ErrorMessage) ? "Lỗi đăng ký!" : result.ErrorMessage;
            Debug.LogWarning($"[AWS] Đăng ký thất bại: {msg}");
            OnRegisterFailed?.Invoke("Lỗi đăng ký: " + msg);
        }
    }

    public async void LoginUser(string email, string password)
    {
        email = (email ?? "").Trim();
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            OnLoginFailed?.Invoke("Email hoặc mật khẩu không được để trống!");
            return;
        }

        Debug.Log($"[AWS] Đang đăng nhập với email: {email}");
        var result = await AwsApiClient.PostAsync<AuthResponse>(
            "/auth/login",
            new AuthRequest { email = email, password = password },
            requiresAuth: false
        );

        if (result.Success && result.Data != null && !string.IsNullOrEmpty(result.Data.idToken))
        {
            SaveSession(result.Data);
            Debug.Log($"[AWS] Đăng nhập thành công UID: {CurrentUserId}");
            OnLoginSuccess?.Invoke(string.IsNullOrEmpty(result.Data.message) ? "Đăng nhập thành công!" : result.Data.message);
        }
        else
        {
            string msg = string.IsNullOrEmpty(result.ErrorMessage) ? "Lỗi đăng nhập!" : result.ErrorMessage;
            Debug.LogWarning($"[AWS] Đăng nhập thất bại: {msg}");
            OnLoginFailed?.Invoke("Lỗi đăng nhập: " + msg);
        }
    }

    public async void RequestForgotPassword(string email)
    {
        email = (email ?? "").Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        {
            OnForgotPasswordFailed?.Invoke("Vui lòng nhập địa chỉ email hợp lệ!");
            return;
        }

        var result = await AwsApiClient.PostAsync<MessageResponse>(
            "/auth/forgot-password",
            new ForgotPasswordRequest { email = email },
            requiresAuth: false
        );

        if (result.Success)
        {
            string msg = result.Data != null && !string.IsNullOrEmpty(result.Data.message)
                ? result.Data.message
                : "Đã gửi mã xác thực OTP tới email của bạn!";
            OnForgotPasswordCodeSent?.Invoke(msg);
        }
        else
        {
            OnForgotPasswordFailed?.Invoke(string.IsNullOrEmpty(result.ErrorMessage) ? "Không thể gửi mã OTP!" : result.ErrorMessage);
        }
    }

    public async void ConfirmForgotPassword(string email, string code, string newPassword)
    {
        email = (email ?? "").Trim().ToLowerInvariant();
        code = (code ?? "").Trim();
        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        {
            OnPasswordResetFailed?.Invoke("Vui lòng nhập địa chỉ email hợp lệ!");
            return;
        }
        if (string.IsNullOrEmpty(code))
        {
            OnPasswordResetFailed?.Invoke("Vui lòng nhập mã xác thực OTP!");
            return;
        }
        if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
        {
            OnPasswordResetFailed?.Invoke("Mật khẩu mới phải có ít nhất 6 ký tự!");
            return;
        }

        var result = await AwsApiClient.PostAsync<MessageResponse>(
            "/auth/confirm-forgot-password",
            new ConfirmForgotPasswordRequest { email = email, code = code, newPassword = newPassword },
            requiresAuth: false
        );

        if (result.Success)
        {
            string msg = result.Data != null && !string.IsNullOrEmpty(result.Data.message)
                ? result.Data.message
                : "Đặt lại mật khẩu thành công! Hãy đăng nhập lại.";
            OnPasswordResetSuccess?.Invoke(msg);
        }
        else
        {
            OnPasswordResetFailed?.Invoke(string.IsNullOrEmpty(result.ErrorMessage) ? "Đặt lại mật khẩu thất bại!" : result.ErrorMessage);
        }
    }

    public async void PreloadOAuthConfig()
    {
        if (cachedOAuthConfig != null || isLoadingOAuthConfig) return;
        isLoadingOAuthConfig = true;
        try
        {
            await FetchOAuthConfigAsync();
        }
        finally
        {
            isLoadingOAuthConfig = false;
        }
    }

    private async Task<OAuthConfigResponse> FetchOAuthConfigAsync()
    {
        var cfgRes = await AwsApiClient.GetAsync<OAuthConfigResponse>("/auth/oauth-config", requiresAuth: false);
        if (cfgRes.Success && cfgRes.Data != null)
        {
            cachedOAuthConfig = cfgRes.Data;
            return cachedOAuthConfig;
        }
        return null;
    }

    public async void StartGoogleLogin()
    {
        // Use preloaded config synchronously so window.open runs directly inside the click gesture
        OAuthConfigResponse cfg = cachedOAuthConfig;
        if (cfg == null)
        {
            cfg = await FetchOAuthConfigAsync();
        }

        if (cfg == null)
        {
            OnLoginFailed?.Invoke("Không thể kết nối đăng nhập Google lúc này!");
            return;
        }

        if (!cfg.googleEnabled || string.IsNullOrEmpty(cfg.cognitoDomain))
        {
            OnLoginFailed?.Invoke("Đăng nhập Google chưa được kích hoạt trên máy chủ!");
            return;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        string state = GenerateRandomBase64Url(24);
        string verifier = GenerateRandomBase64Url(32);
        string challenge = ComputeSha256Base64Url(verifier);
        string redirectUri = cfg.redirectUri;
        string authUrl = $"https://{cfg.cognitoDomain}/oauth2/authorize" +
                         $"?response_type=code" +
                         $"&identity_provider=Google" +
                         $"&client_id={Uri.EscapeDataString(cfg.clientId)}" +
                         $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                         $"&scope=openid+email+profile" +
                         $"&prompt=select_account" +
                         $"&state={Uri.EscapeDataString(state)}" +
                         $"&code_challenge={Uri.EscapeDataString(challenge)}" +
                         $"&code_challenge_method=S256";
        ZS_StartOAuthPopup(gameObject.name, authUrl, state, verifier, redirectUri);
#else
        OnLoginFailed?.Invoke("Đăng nhập Google hiện hỗ trợ trực tiếp trên phiên bản Web!");
#endif
    }

    public void OnWebGLGoogleOAuthResult(string jsonPayload)
    {
        try
        {
            PendingOAuthPayload payload = JsonUtility.FromJson<PendingOAuthPayload>(jsonPayload);
            if (payload != null && !string.IsNullOrEmpty(payload.code) && !string.IsNullOrEmpty(payload.codeVerifier))
            {
                _ = ExchangeGoogleCodeAsync(payload.code, payload.redirectUri, payload.codeVerifier);
            }
            else
            {
                OnLoginFailed?.Invoke("Xác thực Google thất bại, vui lòng thử lại!");
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Auth] Google popup payload error: " + ex.Message);
            OnLoginFailed?.Invoke("Xác thực Google thất bại, vui lòng thử lại!");
        }
    }

    public void OnWebGLGoogleOAuthCancelled(string reason)
    {
        if (reason == "closed")
            OnLoginFailed?.Invoke("Đã hủy đăng nhập Google.");
        else
            OnLoginFailed?.Invoke("Đăng nhập Google thất bại, vui lòng thử lại!");
    }

    public void CheckPendingGoogleCallback()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        try
        {
            string raw = ZS_ConsumePendingOAuth();
            if (string.IsNullOrEmpty(raw)) return;

            PendingOAuthPayload payload = JsonUtility.FromJson<PendingOAuthPayload>(raw);
            if (payload != null && !string.IsNullOrEmpty(payload.code) && !string.IsNullOrEmpty(payload.codeVerifier))
            {
                _ = ExchangeGoogleCodeAsync(payload.code, payload.redirectUri, payload.codeVerifier);
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Auth] Google callback parse error: " + ex.Message);
        }
#endif
    }

    public async Task ExchangeGoogleCodeAsync(string code, string redirectUri, string codeVerifier)
    {
        var result = await AwsApiClient.PostAsync<AuthResponse>(
            "/auth/google/exchange",
            new GoogleExchangeRequest
            {
                code = code,
                redirectUri = redirectUri,
                codeVerifier = codeVerifier
            },
            requiresAuth: false
        );

        if (result.Success && result.Data != null && !string.IsNullOrEmpty(result.Data.idToken))
        {
            SaveSession(result.Data);
            OnLoginSuccess?.Invoke(string.IsNullOrEmpty(result.Data.message) ? "Đăng nhập Google thành công!" : result.Data.message);
        }
        else
        {
            string msg = string.IsNullOrEmpty(result.ErrorMessage) ? "Đăng nhập Google thất bại!" : result.ErrorMessage;
            OnLoginFailed?.Invoke(msg);
        }
    }

    private static string GenerateRandomBase64Url(int byteCount)
    {
        byte[] bytes = new byte[byteCount];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(bytes);
        }
        return Base64UrlEncode(bytes);
    }

    private static string ComputeSha256Base64Url(string input)
    {
        using (var sha = SHA256.Create())
        {
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Base64UrlEncode(hash);
        }
    }

    private static string Base64UrlEncode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    public Task<bool> TryRefreshTokenAsync()
    {
        if (activeRefreshTask != null)
            return activeRefreshTask;

        activeRefreshTask = RefreshTokenInternalAsync();
        return activeRefreshTask;
    }

    private async Task<bool> RefreshTokenInternalAsync()
    {
        try
        {
            if (string.IsNullOrEmpty(RefreshToken))
                return false;

            var result = await AwsApiClient.PostAsync<AuthResponse>(
                "/auth/refresh",
                new RefreshRequest { refreshToken = RefreshToken },
                requiresAuth: false
            );

            if (result.Success && result.Data != null && !string.IsNullOrEmpty(result.Data.idToken))
            {
                IdToken = result.Data.idToken;
                if (!string.IsNullOrEmpty(result.Data.accessToken))
                    AccessToken = result.Data.accessToken;

                if (rememberSession)
                    PersistSession();

                Debug.Log("[AWS] Đã làm mới phiên đăng nhập thành công.");
                return true;
            }

            Debug.LogWarning("[AWS] Không thể làm mới token: " + result.ErrorMessage);
            return false;
        }
        finally
        {
            activeRefreshTask = null;
        }
    }

    public void SignOut()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (cachedOAuthConfig != null && !string.IsNullOrEmpty(cachedOAuthConfig.cognitoDomain))
        {
            string logoutUrl = $"https://{cachedOAuthConfig.cognitoDomain}/logout" +
                               $"?client_id={Uri.EscapeDataString(cachedOAuthConfig.clientId)}" +
                               $"&logout_uri={Uri.EscapeDataString(cachedOAuthConfig.redirectUri)}";
            ZS_SilentCognitoLogout(logoutUrl);
        }
#endif
        ClearSession();
        if (DataGame.Instance != null)
            DataGame.Instance.ClearProfile();

        Debug.Log("[AWS] Đã đăng xuất.");
        SceneManager.LoadScene("StartGame");
    }

    private void SaveSession(AuthResponse auth)
    {
        CurrentUserId = auth.userId ?? "";
        CurrentEmail = auth.email ?? "";
        IdToken = auth.idToken ?? "";
        AccessToken = auth.accessToken ?? "";
        if (!string.IsNullOrEmpty(auth.refreshToken))
            RefreshToken = auth.refreshToken;

        if (rememberSession)
            PersistSession();
    }

    private void PersistSession()
    {
        PlayerPrefs.SetString(PREF_USER_ID, CurrentUserId);
        PlayerPrefs.SetString(PREF_EMAIL, CurrentEmail);
        PlayerPrefs.SetString(PREF_ID_TOKEN, IdToken);
        PlayerPrefs.SetString(PREF_ACCESS_TOKEN, AccessToken);
        PlayerPrefs.SetString(PREF_REFRESH_TOKEN, RefreshToken);
        PlayerPrefs.Save();
    }

    private void LoadSavedSession()
    {
        CurrentUserId = PlayerPrefs.GetString(PREF_USER_ID, "");
        CurrentEmail = PlayerPrefs.GetString(PREF_EMAIL, "");
        IdToken = PlayerPrefs.GetString(PREF_ID_TOKEN, "");
        AccessToken = PlayerPrefs.GetString(PREF_ACCESS_TOKEN, "");
        RefreshToken = PlayerPrefs.GetString(PREF_REFRESH_TOKEN, "");
    }

    private void ClearSession()
    {
        CurrentUserId = "";
        CurrentEmail = "";
        IdToken = "";
        AccessToken = "";
        RefreshToken = "";

        PlayerPrefs.DeleteKey(PREF_USER_ID);
        PlayerPrefs.DeleteKey(PREF_EMAIL);
        PlayerPrefs.DeleteKey(PREF_ID_TOKEN);
        PlayerPrefs.DeleteKey(PREF_ACCESS_TOKEN);
        PlayerPrefs.DeleteKey(PREF_REFRESH_TOKEN);
        PlayerPrefs.Save();
    }
}
