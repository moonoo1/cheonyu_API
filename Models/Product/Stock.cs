namespace CheonyuAPI.Models.Product;

/// <summary>
/// 재고 정보
/// </summary>
public class StockInfo
{
    public int pCode { get; set; }
    public string pState { get; set; } = string.Empty;
    public string pName { get; set; } = string.Empty;
    public int pStockCount { get; set; }
    public List<StockOption> pOptions { get; set; } = new();
}

/// <summary>
/// 재고 옵션 정보
/// </summary>
public class StockOption
{
    public int opCode { get; set; }
    public string opName { get; set; } = string.Empty;
    public int opStockCount { get; set; }
}

/// <summary>
/// 판매종료 상품 정보
/// </summary>
public class EndedProduct
{
    public string pLastUpdate { get; set; } = string.Empty;
    public int pCode { get; set; }
    public string pBrand { get; set; } = string.Empty;
    public string pName { get; set; } = string.Empty;
}
