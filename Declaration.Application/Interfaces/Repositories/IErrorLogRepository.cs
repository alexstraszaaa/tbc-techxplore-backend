using Declaration.Domain.Entity.Error;


namespace Declaration.Application.Interfaces.Repositories
{
    public interface IErrorLogRepository
    {
        Task AddAsync(ApiErrorLog log, CancellationToken ct = default);
        Task<ApiErrorLog?> GetByTraceIdAsync(string traceId, CancellationToken ct = default);
        Task<IReadOnlyList<ApiErrorLog>> GetLatestAsync(int take = 50, CancellationToken ct = default);
    }
}
