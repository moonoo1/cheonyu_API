using Microsoft.AspNetCore.Mvc;
using CheonyuAPI.Models.Common;
using CheonyuAPI.Models.Product;

namespace CheonyuAPI.Controllers;

/// <summary>
/// 상품 및 재고관리 API 컨트롤러
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
[Tags("02. 상품 및 재고관리")]
public class ProductController : ControllerBase
{
    private readonly ILogger<ProductController> _logger;

    public ProductController(ILogger<ProductController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 상품 조회 (최근 등록순 정렬)
    /// </summary>
    /// <param name="page">페이지 번호 (기본값: 1)</param>
    /// <param name="limit">페이지당 게시물 수 (기본값: 10, 최대: 100)</param>
    /// <param name="pidx">상품번호 예) 12345 또는 12345,12346,123457 (최대 100개)</param>
    /// <param name="cateidx">카테고리번호 예) A 또는 A01 또는 A0102</param>
    /// <returns>상품 목록</returns>
    [HttpGet("product")]
    [ProducesResponseType(typeof(ApiResponse<List<Product>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10,
        [FromQuery] string? pidx = null,
        [FromQuery] string? cateidx = null)
    {
        try
        {
            if (limit > 100)
            {
                return BadRequest(ApiResponse<List<Product>>.Error(400, "limit는 100을 초과할 수 없습니다."));
            }

            // 예시 데이터 (실제로는 데이터베이스에서 조회)
            var products = new List<Product>();

            var pagination = new PaginationInfo(products.Count, page, limit);
            return Ok(ApiResponse<List<Product>>.SuccessWithPagination(products, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "상품 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<Product>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 재고 조회 (상품별)
    /// </summary>
    /// <param name="pidx">상품번호 예) 12345 또는 12345,12346,123457 (최대 100개)</param>
    /// <returns>실시간 재고 정보</returns>
    [HttpGet("pstocks")]
    [ProducesResponseType(typeof(ApiResponse<List<StockInfo>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetProductStocks([FromQuery] string pidx)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(pidx))
            {
                return BadRequest(ApiResponse<List<StockInfo>>.Error(400, "상품번호(pidx)는 필수입니다."));
            }

            // 예시 데이터
            var stocks = new List<StockInfo>();

            var pagination = new PaginationInfo(stocks.Count, 1, stocks.Count);
            return Ok(ApiResponse<List<StockInfo>>.SuccessWithPagination(stocks, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "재고 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<StockInfo>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 재고 조회 (시간별)
    /// </summary>
    /// <param name="date">일시 기준 이후에 재고가 변경된 상품만 조회(최대 3일) 예) YYYYMMDDHH (2025072301 / 2025년 7월 23일 01시 이후)</param>
    /// <returns>실시간 재고 정보</returns>
    [HttpGet("pstocks_time")]
    [ProducesResponseType(typeof(ApiResponse<List<StockInfo>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetProductStocksByTime([FromQuery] long date)
    {
        try
        {
            if (date == 0)
            {
                return BadRequest(ApiResponse<List<StockInfo>>.Error(400, "일시(date)는 필수입니다."));
            }

            // 예시 데이터
            var stocks = new List<StockInfo>();

            var pagination = new PaginationInfo(stocks.Count, 1, stocks.Count);
            return Ok(ApiResponse<List<StockInfo>>.SuccessWithPagination(stocks, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "재고 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<StockInfo>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 판매종료 상품
    /// </summary>
    /// <param name="days">최근 30일, 60일, 90일 단위로 조회</param>
    /// <returns>판매종료 상품 목록</returns>
    [HttpGet("pstate_end")]
    [ProducesResponseType(typeof(ApiResponse<List<EndedProduct>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetEndedProducts([FromQuery] int days)
    {
        try
        {
            if (days != 30 && days != 60 && days != 90)
            {
                return BadRequest(ApiResponse<List<EndedProduct>>.Error(400, "days는 30, 60, 90 중 하나여야 합니다."));
            }

            // 예시 데이터
            var products = new List<EndedProduct>();

            var pagination = new PaginationInfo(products.Count, 1, products.Count);
            return Ok(ApiResponse<List<EndedProduct>>.SuccessWithPagination(products, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "판매종료 상품 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<EndedProduct>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }
}
