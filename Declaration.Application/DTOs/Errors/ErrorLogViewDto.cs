namespace Declaration.Application.DTOs.Errors
{
    public sealed record ErrorLogViewDto(
        long Id,
        DateTime CreatedAtUtc,
        string TraceId,
        int StatusCode,
        string ErrorCode,
        string ErrorMessage,
        string? ExceptionType,
        string? ExceptionMessage,
        string? StackTrace,
        string? RequestPath,
        string? HttpMethod,
        string? QueryString,
        string? UserId,
        string? EnvironmentName);
}
