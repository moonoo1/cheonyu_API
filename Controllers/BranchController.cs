using Microsoft.AspNetCore.Mvc;
using CheonyuAPI.Models.Common;
using CheonyuAPI.Models.Branch;

namespace CheonyuAPI.Controllers;

/// <summary>
/// 가맹점 관리 API 컨트롤러
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
[Tags("06. 가맹점관리")]
public class BranchController : ControllerBase
{
    private readonly ILogger<BranchController> _logger;

    public BranchController(ILogger<BranchController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// 가맹점 조회
    /// </summary>
    /// <param name="page">페이지 번호 (기본값: 1)</param>
    /// <param name="limit">페이지당 항목 수 (기본값: 20)</param>
    /// <param name="branch_code">가맹점 코드 검색어</param>
    /// <param name="branch_name">가맹점명 검색어</param>
    /// <param name="owner_name">대표자명 검색어</param>
    /// <param name="hp">휴대폰번호 검색어</param>
    /// <returns>가맹점 목록</returns>
    [HttpPost("branch_list")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(ApiResponse<List<Branch>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetBranches(
        [FromForm] int page = 1,
        [FromForm] int limit = 20,
        [FromForm] string? branch_code = null,
        [FromForm] string? branch_name = null,
        [FromForm] string? owner_name = null,
        [FromForm] string? hp = null)
    {
        try
        {
            // 예시 데이터
            var branches = new List<Branch>();

            var pagination = new PaginationInfo(branches.Count, page, limit);
            return Ok(ApiResponse<List<Branch>>.SuccessWithPagination(branches, pagination));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "가맹점 조회 중 오류 발생");
            return StatusCode(500, ApiResponse<List<Branch>>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 가맹점 등록
    /// </summary>
    [HttpPost("branch_create")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(ApiResponse<Branch>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult CreateBranch(
        [FromForm] string branch_name,
        [FromForm] string owner_name,
        [FromForm] string hp,
        [FromForm] string address,
        [FromForm] string zipcode)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(branch_name) || string.IsNullOrWhiteSpace(owner_name) ||
                string.IsNullOrWhiteSpace(hp) || string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(zipcode))
            {
                return BadRequest(ApiResponse<Branch>.Error(400, "필수 파라미터가 누락되었습니다."));
            }

            // 예시 데이터 (실제로는 데이터베이스에 저장)
            var branch = new Branch
            {
                BRANCHCD = $"PM-{Random.Shared.Next(100, 999)}",
                BRANCHNM = branch_name,
                NAME = owner_name,
                HP = hp,
                ADDR = address,
                ZIPCODE = zipcode,
                STATUS = "사용중",
                REG_AT = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                MOD_AT = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            return Ok(ApiResponse<Branch>.Success(branch));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "가맹점 등록 중 오류 발생");
            return StatusCode(500, ApiResponse<Branch>.Error(500, "서버 오류가 발생했습니다."));
        }
    }

    /// <summary>
    /// 가맹점 정보 수정
    /// </summary>
    [HttpPost("branch_update")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult UpdateBranch(
        [FromForm] string BRANCHCD,
        [FromForm] string? BRANCHNM = null,
        [FromForm] string? NAME = null,
        [FromForm] string? HP = null,
        [FromForm] string? ADDR = null,
        [FromForm] string? ZIPCODE = null,
        [FromForm] string? STATUS = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(BRANCHCD))
            {
                return BadRequest(ApiResponse<object>.Error(400, "BRANCHCD는 필수입니다."));
            }

            // 실제로는 데이터베이스에서 업데이트
            return Ok(ApiResponse<object>.Success(new { message = "가맹점 정보가 수정되었습니다." }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "가맹점 수정 중 오류 발생");
            return StatusCode(500, ApiResponse<object>.Error(500, "서버 오류가 발생했습니다."));
        }
    }
}
