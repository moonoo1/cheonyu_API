namespace CheonyuAPI.Models.MyPage;

/// <summary>
/// API 호출 로그
/// </summary>
public class ApiLog
{
    public int IDX { get; set; }
    public string ENDPOINT { get; set; } = string.Empty;
    public string METHOD { get; set; } = string.Empty;
    public int RESPONSE_HTTP_CODE { get; set; }
    public int EXECUTION_TIME_MS { get; set; }
    public string REQUESTED_AT { get; set; } = string.Empty;
}

/// <summary>
/// API 호출 로그 상세
/// </summary>
public class ApiLogDetail : ApiLog
{
    public string REQUEST_HEADERS { get; set; } = string.Empty;
    public string REQUEST_PAYLOAD { get; set; } = string.Empty;
    public string RESPONSE_BODY { get; set; } = string.Empty;
    public string IPADDR { get; set; } = string.Empty;
}
