namespace CheonyuAPI.Models.Common;

/// <summary>
/// 카테고리 정보
/// </summary>
public class Category
{
    /// <summary>
    /// 카테고리 코드 (A: 1차(1자리), 01: 2차(2자리), 02: 3차(2자리))
    /// </summary>
    public string CateCD { get; set; } = string.Empty;

    /// <summary>
    /// 1차 카테고리 이름
    /// </summary>
    public string CateNM1 { get; set; } = string.Empty;

    /// <summary>
    /// 2차 카테고리 이름
    /// </summary>
    public string CateNM2 { get; set; } = string.Empty;

    /// <summary>
    /// 3차 카테고리 이름
    /// </summary>
    public string CateNM3 { get; set; } = string.Empty;
}
