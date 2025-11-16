namespace CheonyuAPI.Models.Branch;

/// <summary>
/// 가맹점 정보
/// </summary>
public class Branch
{
    public string BRANCHCD { get; set; } = string.Empty;
    public string BRANCHNM { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string HP { get; set; } = string.Empty;
    public string ADDR { get; set; } = string.Empty;
    public string ZIPCODE { get; set; } = string.Empty;
    public string STATUS { get; set; } = string.Empty;
    public string REG_AT { get; set; } = string.Empty;
    public string MOD_AT { get; set; } = string.Empty;
}

/// <summary>
/// 가맹점 주문 생성 요청
/// </summary>
public class BranchOrderCreateRequest
{
    public string branch_code { get; set; } = string.Empty;
    public string branch_order_code { get; set; } = string.Empty;
    public string shipping_message { get; set; } = string.Empty;
    public List<BranchOrderItem> items { get; set; } = new();
}

/// <summary>
/// 가맹점 주문 아이템
/// </summary>
public class BranchOrderItem
{
    public int pidx { get; set; }
    public int opidx { get; set; }
    public int quantity { get; set; }
}

/// <summary>
/// 가맹점 주문 생성 응답
/// </summary>
public class BranchOrderCreateData
{
    public int success_count { get; set; }
    public int failure_count { get; set; }
    public List<BranchOrderSuccessItem> successes { get; set; } = new();
    public List<BranchOrderFailureItem> failures { get; set; } = new();
}

public class BranchOrderSuccessItem
{
    public string branch_order_code { get; set; } = string.Empty;
    public string new_order_code { get; set; } = string.Empty;
}

public class BranchOrderFailureItem
{
    public string branch_order_code { get; set; } = string.Empty;
    public List<string> errors { get; set; } = new();
}

/// <summary>
/// 가맹점 주문 요약 정보
/// </summary>
public class BranchOrderSummary
{
    public string OCODE { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string HP { get; set; } = string.Empty;
    public string ZIPCODE { get; set; } = string.Empty;
    public string ADDR { get; set; } = string.Empty;
    public string MSG { get; set; } = string.Empty;
    public string PAY { get; set; } = string.Empty;
    public string BRANCHCD { get; set; } = string.Empty;
    public string BRANCHOCD { get; set; } = string.Empty;
    public string REG_AT { get; set; } = string.Empty;
    public string DSTATUS { get; set; } = string.Empty;
    public string DSEND_AT { get; set; } = string.Empty;
    public string DCOMPANY { get; set; } = string.Empty;
    public string DTRACKINGNO { get; set; } = string.Empty;
    public string? CANCEL_STATUS { get; set; }
    public string? CANCEL_AT { get; set; }
    public string? CANCEL_MSG { get; set; }
}

/// <summary>
/// 가맹점 주문 상세 정보
/// </summary>
public class BranchOrderDetail
{
    public string OCODE { get; set; } = string.Empty;
    public string NAME { get; set; } = string.Empty;
    public string HP { get; set; } = string.Empty;
    public string ZIPCODE { get; set; } = string.Empty;
    public string ADDR { get; set; } = string.Empty;
    public string MSG { get; set; } = string.Empty;
    public int PAY { get; set; }
    public string BRANCHCD { get; set; } = string.Empty;
    public string BRANCHOCD { get; set; } = string.Empty;
    public string REG_AT { get; set; } = string.Empty;
    public string DSTATUS { get; set; } = string.Empty;
    public string DSEND_AT { get; set; } = string.Empty;
    public string DCOMPANY { get; set; } = string.Empty;
    public string DTRACKINGNO { get; set; } = string.Empty;
    public List<OrderDetailItem> ITEMS { get; set; } = new();
    public PaymentDetail PAY_DETAIL { get; set; } = new();
}

public class OrderDetailItem
{
    public int product_id { get; set; }
    public int option_id { get; set; }
    public string product_name { get; set; } = string.Empty;
    public string option_name { get; set; } = string.Empty;
    public string barcode { get; set; } = string.Empty;
    public int quantity { get; set; }
    public decimal retail_price { get; set; }
    public decimal supply_price { get; set; }
    public decimal subtotal { get; set; }
}

public class PaymentDetail
{
    public int ITEMS { get; set; }
    public int SHIPPING { get; set; }
}
