using Microsoft.AspNetCore.Mvc;
using CheonyuAPI.Models.Common;

namespace CheonyuAPI.Controllers;

/// <summary>
/// 공통 API 컨트롤러
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
[Tags("01. 공통")]
public class CommonController : ControllerBase
{
    private readonly ILogger<CommonController> _logger;

    public CommonController(ILogger<CommonController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 서버 상태 확인
    /// </summary>
    /// <returns>서버 및 데이터베이스 상태</returns>
    [HttpGet("status")]
    [ProducesResponseType(typeof(ApiResponse<StatusData>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetStatus()
    {
        try
        {
            var statusData = new StatusData
            {
                WebServer = new ServerStatus { Status = "ok" },
                Database = new ServerStatus { Status = "ok" }
            };

            return Ok(ApiResponse<StatusData>.Success(statusData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "서버 상태 확인 중 오류 발생");
            return StatusCode(500, ApiResponse<StatusData>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 카테고리 목록 조회
    /// </summary>
    /// <returns>1차, 2차, 3차 카테고리 전체 목록</returns>
    [HttpGet("category")]
    [ProducesResponseType(typeof(ApiResponse<List<Category>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetCategories()
    {
        try
        {
            // 예시 데이터 (실제로는 데이터베이스에서 조회)
            var categories = new List<Category>
            {
                new Category
                {
                    CateCD = "A0102",
                    CateNM1 = "문구",
                    CateNM2 = "다이어리 / 캘린더",
                    CateNM3 = "일러스트/캐릭터"
                }
            };

            var pagination = new PaginationInfo(categories.Count, 1, categories.Count);
            return Ok(ApiResponse<List<Category>>.SuccessWithPagination(categories, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "카테고리 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<Category>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 공지사항 조회
    /// </summary>
    /// <param name="page">페이지 번호 (기본값: 1)</param>
    /// <param name="limit">페이지당 게시물 수 (기본값: 10, 최대: 100)</param>
    /// <returns>공지사항 목록</returns>
    [HttpGet("notice")]
    [ProducesResponseType(typeof(ApiResponse<List<Notice>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetNotices([FromQuery] int page = 1, [FromQuery] int limit = 10)
    {
        try
        {
            if (limit > 100)
            {
                return BadRequest(ApiResponse<List<Notice>>.Error(400, "limit는 100을 초과할 수 없습니다."));
            }

            // 예시 데이터 (실제로는 데이터베이스에서 조회)
            var notices = new List<Notice>
            {
                new Notice
                {
                    IDX = 123,
                    Btitle = "새로운 공지사항입니다.",
                    Bcontent = "공지사항 내용",
                    BregDate = "2025-07-21"
                }
            };

            var pagination = new PaginationInfo(notices.Count, page, limit);
            return Ok(ApiResponse<List<Notice>>.SuccessWithPagination(notices, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "공지사항 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<Notice>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 브랜드 목록 조회
    /// </summary>
    /// <returns>브랜드 전체 목록</returns>
    [HttpGet("brand")]
    [ProducesResponseType(typeof(ApiResponse<List<Brand>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetBrands()
    {
        try
        {
            // 예시 데이터 (실제로는 데이터베이스에서 조회)
            var brands = new List<Brand>
            {
                new Brand
                {
                    IDX = 39,
                    NAME_KOR = "인디고",
                    NAME_ENG = "Indigo"
                }
            };

            var pagination = new PaginationInfo(brands.Count, 1, brands.Count);
            return Ok(ApiResponse<List<Brand>>.SuccessWithPagination(brands, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "브랜드 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<Brand>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }
}
