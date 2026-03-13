using Declaration.Application.DTOs.Errors;

namespace Declaration.Application.Interfaces.Services.Logging
{
    public interface IErrorLogQueryService
    {
        Task<ErrorLogDetailDto?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<ErrorLogDetailDto?> GetByTraceIdAsync(string traceId, CancellationToken ct = default);
        Task<PagedResult<ErrorLogListItemDto>> SearchAsync(ErrorLogFilter filter, CancellationToken ct = default);
    }
}
