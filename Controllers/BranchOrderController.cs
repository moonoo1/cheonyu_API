using Microsoft.AspNetCore.Mvc;
using CheonyuAPI.Models.Common;
using CheonyuAPI.Models.Branch;
using System.Text.Json;

namespace CheonyuAPI.Controllers;

/// <summary>
/// 가맹점 주문관리 API 컨트롤러
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
[Tags("07. 가맹점 주문관리")]
public class BranchOrderController : ControllerBase
{
    private readonly ILogger<BranchOrderController> _logger;

    public BranchOrderController(ILogger<BranchOrderController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 가맹점 주문 접수
    /// </summary>
    [HttpPost("order_branch_create")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(ApiResponse<BranchOrderCreateData>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult CreateBranchOrder([FromForm] string payload)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(payload))
            {
                return BadRequest(ApiResponse<BranchOrderCreateData>.Error(400, "payload는 필수입니다."));
            }

            var orders = JsonSerializer.Deserialize<List<BranchOrderCreateRequest>>(payload);
            if (orders == null || orders.Count == 0)
            {
                return BadRequest(ApiResponse<BranchOrderCreateData>.Error(400, "유효한 주문 정보가 없습니다."));
            }

            var result = new BranchOrderCreateData
            {
                success_count = 0,
                failure_count = 0,
                successes = new List<BranchOrderSuccessItem>(),
                failures = new List<BranchOrderFailureItem>()
            };

            foreach (var order in orders)
            {
                result.success_count++;
                result.successes.Add(new BranchOrderSuccessItem
                {
                    branch_order_code = order.branch_order_code,
                    new_order_code = $"P{DateTime.Now:yyMMdd}-{Random.Shared.Next(100000, 999999)}"
                });
            }

            return Ok(ApiResponse<BranchOrderCreateData>.Success(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "가맹점 주문 접수 중 오류 발생");
            return StatusCode(500, ApiResponse<BranchOrderCreateData>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 가맹점 주문 목록 조회
    /// </summary>
    [HttpPost("order_branch_list")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(ApiResponse<List<BranchOrderSummary>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetBranchOrders(
        [FromForm] string? start_date = null,
        [FromForm] string? end_date = null,
        [FromForm] string? order_code = null,
        [FromForm] string? branch_order_code = null,
        [FromForm] string? branch_code = null)
    {
        try
        {
            var orders = new List<BranchOrderSummary>();
            return Ok(ApiResponse<List<BranchOrderSummary>>.Success(orders));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "가맹점 주문 목록 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<BranchOrderSummary>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 가맹점 주문 상세 조회
    /// </summary>
    [HttpPost("order_branch_detail")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(ApiResponse<BranchOrderDetail>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetBranchOrderDetail(
        [FromForm] string? order_code = null,
        [FromForm] string? branch_order_code = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(order_code) && string.IsNullOrWhiteSpace(branch_order_code))
            {
                return BadRequest(ApiResponse<BranchOrderDetail>.Error(400, "order_code 또는 branch_order_code 중 하나는 필수입니다."));
            }

            // 예시 데이터
            var orderDetail = new BranchOrderDetail();
            var pagination = new PaginationInfo(1, 1, 1);

            return Ok(ApiResponse<BranchOrderDetail>.SuccessWithPagination(orderDetail, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "가맹점 주문 상세 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<BranchOrderDetail>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 가맹점 주문 취소 내역 조회
    /// </summary>
    [HttpPost("order_branch_list_cancel")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(ApiResponse<List<BranchOrderSummary>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetBranchOrdersCancelled(
        [FromForm] string? start_date = null,
        [FromForm] string? end_date = null,
        [FromForm] string? order_code = null,
        [FromForm] string? branch_order_code = null,
        [FromForm] string? branch_code = null)
    {
        try
        {
            var orders = new List<BranchOrderSummary>();
            return Ok(ApiResponse<List<BranchOrderSummary>>.Success(orders));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "가맹점 주문 취소 내역 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<BranchOrderSummary>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 가맹점 주문 취소 신청
    /// </summary>
    [HttpPost("order_branch_cancel")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult CancelBranchOrder(
        [FromForm] string? order_code = null,
        [FromForm] string? branch_order_code = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(order_code) && string.IsNullOrWhiteSpace(branch_order_code))
            {
                return BadRequest(ApiResponse<object>.Error(400, "주문번호가 누락되었습니다."));
            }

            return Ok(ApiResponse<object>.Success(new { message = "Success" }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "가맹점 주문 취소 중 오류 발생");
            return StatusCode(500, ApiResponse<object>.Error(500, "서버 오류가 발생했습니다."));
        }
    }
}
