namespace CheonyuAPI.Models.Product;

/// <summary>
/// 상품 정보
/// </summary>
public class Product
{
    public int pCode { get; set; }
    public string pCateCode { get; set; } = string.Empty;
    public string pCate1 { get; set; } = string.Empty;
    public string pCate2 { get; set; } = string.Empty;
    public string pCate3 { get; set; } = string.Empty;
    public string pName { get; set; } = string.Empty;
    public string pNameEng { get; set; } = string.Empty;
    public string pKeyword { get; set; } = string.Empty;
    public string pKeywordEng { get; set; } = string.Empty;
    public string pBarcode { get; set; } = string.Empty;
    public string pBarcodeSingle { get; set; } = string.Empty;
    public string pMaker { get; set; } = string.Empty;
    public string pBrand { get; set; } = string.Empty;
    public string pResource { get; set; } = string.Empty;
    public string pSize { get; set; } = string.Empty;
    public string pWeight { get; set; } = string.Empty;
    public string pComponent { get; set; } = string.Empty;
    public string pMadeIn { get; set; } = string.Empty;
    public string pSafeAdult { get; set; } = string.Empty;
    public string pCertify { get; set; } = string.Empty;
    public string pSecure { get; set; } = string.Empty;
    public string pContent { get; set; } = string.Empty;
    public int pStockCount { get; set; }
    public int pdeliveprice { get; set; }
    public int pPrice { get; set; }
    public List<PriceInfo> pSprice { get; set; } = new();
    public int pOptionUse { get; set; }
    public string pFixedprice { get; set; } = string.Empty;
    public string pStatus { get; set; } = string.Empty;
    public int PonlinePrice { get; set; }
    public string notonlinesale { get; set; } = string.Empty;
    public int pSetItem { get; set; }
    public int pBoxIn { get; set; }
    public string imgpayment { get; set; } = string.Empty;
    public string pRegdate { get; set; } = string.Empty;
    public string pLastUpdate { get; set; } = string.Empty;
    public string pFile1 { get; set; } = string.Empty;
    public string pFile2 { get; set; } = string.Empty;
    public string pFile3 { get; set; } = string.Empty;
    public string pFile4 { get; set; } = string.Empty;
    public string pFile5 { get; set; } = string.Empty;
    public List<ProductOption> pOptions { get; set; } = new();
    public List<string> pInfos { get; set; } = new();
}

/// <summary>
/// 도매가 정보
/// </summary>
public class PriceInfo
{
    public int dcPrice { get; set; }
    public int dccnt { get; set; }
}

/// <summary>
/// 상품 옵션 정보
/// </summary>
public class ProductOption
{
    public int opCode { get; set; }
    public string opName { get; set; } = string.Empty;
    public string opBarcode { get; set; } = string.Empty;
    public string opBarcodeSingle { get; set; } = string.Empty;
    public string opValue { get; set; } = string.Empty;
    public int opAddPrice { get; set; }
    public int opStock { get; set; }
}
