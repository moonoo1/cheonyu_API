using Microsoft.AspNetCore.Mvc;
using CheonyuAPI.Models.Common;
using CheonyuAPI.Models.Order;
using System.Text.Json;

namespace CheonyuAPI.Controllers;

/// <summary>
/// 주문관리 API 컨트롤러
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
[Tags("03. 주문관리")]
public class OrderController : ControllerBase
{
    private readonly ILogger<OrderController> _logger;

    public OrderController(ILogger<OrderController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 주문 접수
    /// </summary>
    /// <param name="payload">주문 정보 JSON 배열</param>
    /// <returns>주문 접수 결과</returns>
    [HttpPost("order_create")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(ApiResponse<OrderCreateData>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult CreateOrder([FromForm] string payload)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(payload))
            {
                return BadRequest(ApiResponse<OrderCreateData>.Error(400, "payload는 필수입니다."));
            }

            // JSON 파싱
            var orders = JsonSerializer.Deserialize<List<OrderCreateRequest>>(payload);
            if (orders == null || orders.Count == 0)
            {
                return BadRequest(ApiResponse<OrderCreateData>.Error(400, "유효한 주문 정보가 없습니다."));
            }

            // 주문 처리 로직 (예시)
            var result = new OrderCreateData
            {
                success_count = 0,
                failure_count = 0,
                successes = new List<OrderSuccessItem>(),
                failures = new List<OrderFailureItem>()
            };

            // 실제로는 데이터베이스에 주문을 생성하고 재고를 확인하는 로직이 필요
            foreach (var order in orders)
            {
                // 예시: 모든 주문을 성공으로 처리
                result.success_count++;
                result.successes.Add(new OrderSuccessItem
                {
                    partner_order_code = order.partner_order_code,
                    new_order_code = $"P{DateTime.Now:yyMMdd}-{Random.Shared.Next(100000, 999999)}",
                    order_idx = Random.Shared.Next(1000000, 9999999).ToString(),
                    total_product = "10000",
                    total_delivery = "2500",
                    grand_total = "12500"
                });
            }

            return Ok(ApiResponse<OrderCreateData>.Success(result));
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "주문 JSON 파싱 오류");
            return BadRequest(ApiResponse<OrderCreateData>.Error(400, "유효하지 않은 JSON 형식입니다."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "주문 접수 중 오류 발생");
            return StatusCode(500, ApiResponse<OrderCreateData>.Error(500, "서버 오류가 발생했습니다."));
        }
    }
}
