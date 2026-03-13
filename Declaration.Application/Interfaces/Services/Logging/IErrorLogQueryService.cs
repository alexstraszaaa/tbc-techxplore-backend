using Declaration.Application.DTOs.Errors;

namespace Declaration.Application.Interfaces.Services.Logging
{
    public interface IErrorLogQueryService
    {
        Task<ErrorLogViewDto?> GetByTraceIdAsync(string traceId, CancellationToken ct = default);
        Task<IReadOnlyList<ErrorLogViewDto>> GetLatestAsync(int take = 50, CancellationToken ct = default);
    }
}
