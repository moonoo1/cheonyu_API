namespace CheonyuAPI.Models.Order;

/// <summary>
/// 주문 생성 요청
/// </summary>
public class OrderCreateRequest
{
    public string partner_order_code { get; set; } = string.Empty;
    public string orderer_name { get; set; } = string.Empty;
    public string phone1 { get; set; } = string.Empty;
    public string phone2 { get; set; } = string.Empty;
    public string zipcode { get; set; } = string.Empty;
    public string shipping_address { get; set; } = string.Empty;
    public string shipping_message { get; set; } = string.Empty;
    public List<OrderItem> items { get; set; } = new();
}

/// <summary>
/// 주문 아이템
/// </summary>
public class OrderItem
{
    public int pidx { get; set; }
    public int opidx { get; set; }
    public int quantity { get; set; }
}

/// <summary>
/// 주문 생성 응답 데이터
/// </summary>
public class OrderCreateData
{
    public int success_count { get; set; }
    public int failure_count { get; set; }
    public List<OrderSuccessItem> successes { get; set; } = new();
    public List<OrderFailureItem> failures { get; set; } = new();
}

/// <summary>
/// 주문 성공 아이템
/// </summary>
public class OrderSuccessItem
{
    public string partner_order_code { get; set; } = string.Empty;
    public string new_order_code { get; set; } = string.Empty;
    public string order_idx { get; set; } = string.Empty;
    public string total_product { get; set; } = string.Empty;
    public string total_delivery { get; set; } = string.Empty;
    public string grand_total { get; set; } = string.Empty;
}

/// <summary>
/// 주문 실패 아이템
/// </summary>
public class OrderFailureItem
{
    public string partner_order_code { get; set; } = string.Empty;
    public List<string> errors { get; set; } = new();
}
