namespace Declaration.Application.DTOs.Errors
{
    public sealed record ErrorLogListItemDto(
        long Id,
        DateTime CreatedAtUtc,
        string TraceId,
        int StatusCode,
        string ErrorCode,
        string ErrorMessage,
        string? RequestPath,
        string? HttpMethod,
        string? UserId);
}
