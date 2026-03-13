using Declaration.Application.DTOs.Errors;
using Declaration.Domain.Entity.Error;


namespace Declaration.Application.Interfaces.Repositories
{
    public interface IErrorLogRepository
    {
        Task AddAsync(ApiErrorLog log, CancellationToken ct = default);
        Task<ApiErrorLog?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<ApiErrorLog?> GetByTraceIdAsync(string traceId, CancellationToken ct = default);
        Task<(IReadOnlyList<ApiErrorLog> Items, int TotalCount)> SearchAsync(ErrorLogFilter filter, CancellationToken ct = default);
    }
}
