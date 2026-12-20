using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ApiResult<T>
{
    public bool Success;
    public long StatusCode;
    public T Data;
    public string ErrorMessage;
}

public static class AwsApiClient
{
    private const string DefaultApiBaseUrl = "https://jquukmqknb.execute-api.ap-southeast-1.amazonaws.com";
    private static AwsConfig cachedResourcesConfig;

    public static Task<ApiResult<T>> GetAsync<T>(string path, bool requiresAuth = true)
    {
        return SendAsync<T>(UnityWebRequest.kHttpVerbGET, path, null, requiresAuth, true);
    }

    public static Task<ApiResult<T>> PostAsync<T>(string path, object body, bool requiresAuth = true)
    {
        return SendAsync<T>(UnityWebRequest.kHttpVerbPOST, path, body, requiresAuth, true);
    }

    public static Task<ApiResult<T>> PatchAsync<T>(string path, object body, bool requiresAuth = true)
    {
        return SendAsync<T>("PATCH", path, body, requiresAuth, true);
    }

    private static string ResolveBaseUrl()
    {
        if (AwsAuthManager.Instance != null && !string.IsNullOrWhiteSpace(AwsAuthManager.Instance.ApiBaseUrl))
            return AwsAuthManager.Instance.ApiBaseUrl.Trim().TrimEnd('/');

        if (cachedResourcesConfig == null)
            cachedResourcesConfig = Resources.Load<AwsConfig>("AwsConfig");

        if (cachedResourcesConfig != null && !string.IsNullOrWhiteSpace(cachedResourcesConfig.apiBaseUrl))
            return cachedResourcesConfig.apiBaseUrl.Trim().TrimEnd('/');

        return DefaultApiBaseUrl;
    }

    private static int ResolveTimeoutSeconds()
    {
        if (AwsAuthManager.Instance != null)
            return Mathf.Max(5, AwsAuthManager.Instance.RequestTimeoutSeconds);

        if (cachedResourcesConfig == null)
            cachedResourcesConfig = Resources.Load<AwsConfig>("AwsConfig");

        return cachedResourcesConfig != null && cachedResourcesConfig.requestTimeoutSeconds > 0
            ? Mathf.Max(5, cachedResourcesConfig.requestTimeoutSeconds)
            : 15;
    }

    private static async Task<ApiResult<T>> SendAsync<T>(
        string method,
        string path,
        object body,
        bool requiresAuth,
        bool allowRefresh)
    {
        string baseUrl = ResolveBaseUrl();
        if (string.IsNullOrEmpty(baseUrl))
        {
            return new ApiResult<T>
            {
                Success = false,
                StatusCode = 0,
                ErrorMessage = "Không thể kết nối tới trò chơi, vui lòng thử lại sau!"
            };
        }

        if (requiresAuth && (AwsAuthManager.Instance == null || string.IsNullOrEmpty(AwsAuthManager.Instance.IdToken)))
        {
            return new ApiResult<T>
            {
                Success = false,
                StatusCode = 401,
                ErrorMessage = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn."
            };
        }

        string normalizedPath = path.StartsWith("/") ? path : "/" + path;
        string url = baseUrl + normalizedPath;

        using (UnityWebRequest request = new UnityWebRequest(url, method))
        {
            request.timeout = ResolveTimeoutSeconds();
            request.downloadHandler = new DownloadHandlerBuffer();

            if (body != null)
            {
                string jsonBody = JsonUtility.ToJson(body);
                byte[] rawBody = Encoding.UTF8.GetBytes(jsonBody);
                request.uploadHandler = new UploadHandlerRaw(rawBody);
                request.SetRequestHeader("Content-Type", "application/json");
            }

            if (requiresAuth && AwsAuthManager.Instance != null)
            {
                request.SetRequestHeader("Authorization", "Bearer " + AwsAuthManager.Instance.IdToken);
            }

            UnityWebRequestAsyncOperation op = request.SendWebRequest();
            var tcs = new TaskCompletionSource<UnityWebRequest.Result>();
            if (op.isDone)
                tcs.TrySetResult(request.result);
            else
                op.completed += _ => tcs.TrySetResult(request.result);

            await tcs.Task;

            long statusCode = request.responseCode;
            string responseText = request.downloadHandler != null ? request.downloadHandler.text : string.Empty;

            if (statusCode == 401 && requiresAuth && allowRefresh && AwsAuthManager.Instance != null
                && !string.IsNullOrEmpty(AwsAuthManager.Instance.RefreshToken))
            {
                bool refreshed = await AwsAuthManager.Instance.TryRefreshTokenAsync();
                if (refreshed)
                {
                    return await SendAsync<T>(method, path, body, requiresAuth, false);
                }
            }

            bool isHttpOk = request.result == UnityWebRequest.Result.Success && statusCode >= 200 && statusCode < 300;
            if (isHttpOk)
            {
                T parsedData = default;
                if (!string.IsNullOrWhiteSpace(responseText))
                {
                    try
                    {
                        parsedData = JsonUtility.FromJson<T>(responseText);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"[AWS] Lỗi parse JSON phản hồi ({normalizedPath}): {ex.Message}");
                    }
                }

                return new ApiResult<T>
                {
                    Success = true,
                    StatusCode = statusCode,
                    Data = parsedData,
                    ErrorMessage = string.Empty
                };
            }

            string errMsg = ParseErrorMessage(responseText, request.error, statusCode);
            return new ApiResult<T>
            {
                Success = false,
                StatusCode = statusCode,
                ErrorMessage = errMsg
            };
        }
    }

    private static string ParseErrorMessage(string responseText, string networkError, long statusCode)
    {
        if (!string.IsNullOrWhiteSpace(responseText))
        {
            try
            {
                ApiErrorResponse errObj = JsonUtility.FromJson<ApiErrorResponse>(responseText);
                if (errObj != null)
                {
                    if (!string.IsNullOrWhiteSpace(errObj.error)) return errObj.error;
                    if (!string.IsNullOrWhiteSpace(errObj.message)) return errObj.message;
                }
            }
            catch
            {
                // Bỏ qua nếu response không phải JSON chuẩn
            }
        }

        Debug.LogWarning($"[API] Network/HTTP error ({statusCode}): {networkError}");

        if (statusCode == 0 || !string.IsNullOrWhiteSpace(networkError))
            return "Không thể kết nối mạng, vui lòng kiểm tra đường truyền và thử lại!";

        return "Kết nối tạm gián đoạn, vui lòng thử lại sau!";
    }
}
