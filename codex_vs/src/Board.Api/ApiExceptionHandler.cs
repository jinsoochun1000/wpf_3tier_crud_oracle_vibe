using Board.Core;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace Board.Api;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (code, message) = exception switch
        {
            DomainException e => (e.StatusCode, e.Message),
            ValidationException => (400, "입력값을 확인하세요."),
            DbUpdateConcurrencyException => (409, "다른 요청에서 변경하거나 삭제한 게시글입니다. 새로고침하세요."),
            _ => (500, "서버 처리 중 오류가 발생했습니다. 잠시 후 다시 시도하세요.")
        };
        if (code == 500) logger.LogError("Request failed. Type={ExceptionType}, TraceId={TraceId}", exception.GetType().Name, context.TraceIdentifier);
        // 내부 SQL 및 인증 정보를 응답이나 로그에 출력하지 않는다.
        IResult result = exception is ValidationException validation
            ? Results.ValidationProblem(validation.Errors.GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray()))
            : Results.Problem(statusCode: code, title: message, extensions: new Dictionary<string, object?> { ["traceId"] = context.TraceIdentifier });
        await result.ExecuteAsync(context);
        return true;
    }
}
