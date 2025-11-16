namespace CheonyuAPI.Models.Common;

/// <summary>
/// 서버 상태 응답
/// </summary>
public class StatusData
{
    public ServerStatus WebServer { get; set; } = new();
    public ServerStatus Database { get; set; } = new();
}

public class ServerStatus
{
    public string Status { get; set; } = "ok";
}
