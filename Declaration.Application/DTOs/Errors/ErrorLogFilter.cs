

namespace Declaration.Application.DTOs.Errors
{
    public sealed record ErrorLogFilter(
        DateTime? FromUtc = null,
        DateTime? ToUtc = null,
        int? StatusCode = null,
        string? ErrorCode = null,
        string? PathContains = null,
        string? UserId = null,
        string? TraceId = null,
        int Page = 1,
        int PageSize = 50
    );
}
