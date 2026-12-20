using UnityEngine;

[CreateAssetMenu(fileName = "AwsConfig", menuName = "AWS/AWS Config")]
public class AwsConfig : ScriptableObject
{
    [Tooltip("Base URL từ output ApiBaseUrl sau khi deploy AWS SAM (không cần dấu / ở cuối)")]
    public string apiBaseUrl = "https://jquukmqknb.execute-api.ap-southeast-1.amazonaws.com";

    [Tooltip("Thời gian chờ tối đa cho mỗi HTTP request (giây)")]
    public int requestTimeoutSeconds = 15;
}
