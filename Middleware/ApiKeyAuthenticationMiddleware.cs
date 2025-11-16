using CheonyuAPI.Models.Common;
using System.Text.Json;

namespace CheonyuAPI.Middleware;

/// <summary>
/// API Key 인증 미들웨어
/// </summary>
public class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private const string API_KEY_HEADER = "X-API-KEY";

    public ApiKeyAuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Swagger UI 및 API 문서는 인증 제외
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/api-docs"))
        {
            await _next(context);
            return;
        }

        // API Key 검증
        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedApiKey))
        {
            await WriteUnauthorizedResponse(context, "API 키가 입력되지 않았거나 일치하지 않습니다.");
            return;
        }

        // Configuration에서 API Key 가져오기
        var validApiKeys = _configuration.GetSection("ApiKeys").Get<string[]>() ?? Array.Empty<string>();

        if (!validApiKeys.Contains(extractedApiKey.ToString()))
        {
            await WriteUnauthorizedResponse(context, "API 키가 입력되지 않았거나 일치하지 않습니다.");
            return;
        }

        // API Key가 유효하면 다음 미들웨어로 진행
        await _next(context);
    }

    private static async Task WriteUnauthorizedResponse(HttpContext context, string message)
    {
        context.Response.StatusCode = 401;
        context.Response.ContentType = "application/json";

        var response = new
        {
            code = 401,
            message = message
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
