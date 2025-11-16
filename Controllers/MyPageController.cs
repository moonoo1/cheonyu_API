using Microsoft.AspNetCore.Mvc;
using CheonyuAPI.Models.Common;
using CheonyuAPI.Models.MyPage;

namespace CheonyuAPI.Controllers;

/// <summary>
/// 마이페이지 API 컨트롤러
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
[Tags("04. 마이페이지")]
public class MyPageController : ControllerBase
{
    private readonly ILogger<MyPageController> _logger;

    public MyPageController(ILogger<MyPageController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// API 호출 이력 조회
    /// </summary>
    /// <param name="page">페이지 번호 (기본값: 1)</param>
    /// <param name="limit">페이지당 항목 수 (기본값: 10, 최대: 100)</param>
    /// <returns>API 호출 이력 목록</returns>
    [HttpGet("mypage_apilogs")]
    [ProducesResponseType(typeof(ApiResponse<List<ApiLog>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetApiLogs([FromQuery] int page = 1, [FromQuery] int limit = 10)
    {
        try
        {
            if (limit > 100)
            {
                return BadRequest(ApiResponse<List<ApiLog>>.Error(400, "limit는 100을 초과할 수 없습니다."));
            }

            // 예시 데이터
            var logs = new List<ApiLog>();

            var pagination = new PaginationInfo(logs.Count, page, limit);
            return Ok(ApiResponse<List<ApiLog>>.SuccessWithPagination(logs, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API 호출 이력 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<ApiLog>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// API 호출 이력 상세 조회
    /// </summary>
    /// <param name="idx">조회할 로그의 고유 IDX</param>
    /// <returns>API 호출 이력 상세 정보</returns>
    [HttpGet("mypage_apilogs_detail")]
    [ProducesResponseType(typeof(ApiResponse<List<ApiLogDetail>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetApiLogDetail([FromQuery] int idx)
    {
        try
        {
            if (idx <= 0)
            {
                return BadRequest(ApiResponse<List<ApiLogDetail>>.Error(400, "idx는 필수입니다."));
            }

            // 예시 데이터
            var logs = new List<ApiLogDetail>();

            var pagination = new PaginationInfo(logs.Count, 1, 1);
            return Ok(ApiResponse<List<ApiLogDetail>>.SuccessWithPagination(logs, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API 호출 이력 상세 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<ApiLogDetail>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }
}
