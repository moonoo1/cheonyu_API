namespace CheonyuAPI.Models.Common;

/// <summary>
/// 공지사항 정보
/// </summary>
public class Notice
{
    /// <summary>
    /// 공지사항 ID
    /// </summary>
    public int IDX { get; set; }

    /// <summary>
    /// 공지사항 제목
    /// </summary>
    public string Btitle { get; set; } = string.Empty;

    /// <summary>
    /// 공지사항 내용
    /// </summary>
    public string Bcontent { get; set; } = string.Empty;

    /// <summary>
    /// 등록일
    /// </summary>
    public string BregDate { get; set; } = string.Empty;
}
