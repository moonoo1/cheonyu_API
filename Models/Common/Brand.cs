namespace CheonyuAPI.Models.Common;

/// <summary>
/// 브랜드 정보
/// </summary>
public class Brand
{
    /// <summary>
    /// 브랜드 고유번호
    /// </summary>
    public int IDX { get; set; }

    /// <summary>
    /// 브랜드명 국문
    /// </summary>
    public string NAME_KOR { get; set; } = string.Empty;

    /// <summary>
    /// 브랜드명 영문
    /// </summary>
    public string NAME_ENG { get; set; } = string.Empty;
}
