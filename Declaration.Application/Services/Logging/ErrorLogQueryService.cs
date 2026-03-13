using Declaration.Application.DTOs.Errors;
using Declaration.Application.Interfaces.Repositories;
using Declaration.Application.Interfaces.Services.Logging;
using Declaration.Domain.Entity.Error;

namespace Declaration.Application.Services.Logging
{
    public sealed class ErrorLogQueryService : IErrorLogQueryService
    {
        private readonly IErrorLogRepository _repo;

        public ErrorLogQueryService(IErrorLogRepository repo)
        {
            _repo = repo;
        }

        public async Task<ErrorLogViewDto?> GetByTraceIdAsync(string traceId, CancellationToken ct = default)
        {
            var entity = await _repo.GetByTraceIdAsync(traceId, ct);
            return entity is null ? null : Map(entity);
        }

        public async Task<IReadOnlyList<ErrorLogViewDto>> GetLatestAsync(int take = 50, CancellationToken ct = default)
        {
            take = Math.Clamp(take, 1, 200);
            var entities = await _repo.GetLatestAsync(take, ct);
            return entities.Select(Map).ToList();
        }

        private static ErrorLogViewDto Map(ApiErrorLog x) => new(
            x.Id,
            x.CreatedAtUtc,
            x.TraceId,
            x.StatusCode,
            x.ErrorCode,
            x.ErrorMessage,
            x.ExceptionType,
            x.ExceptionMessage,
            x.StackTrace,
            x.RequestPath,
            x.HttpMethod,
            x.QueryString,
            x.UserId,
            x.EnvironmentName);
    }
}
