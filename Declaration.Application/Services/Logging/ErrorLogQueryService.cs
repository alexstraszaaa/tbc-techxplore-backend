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

        public async Task<ErrorLogDetailDto?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            var e = await _repo.GetByIdAsync(id, ct);
            return e is null ? null : MapDetail(e);
        }

        public async Task<ErrorLogDetailDto?> GetByTraceIdAsync(string traceId, CancellationToken ct = default)
        {
            var e = await _repo.GetByTraceIdAsync(traceId, ct);
            return e is null ? null : MapDetail(e);
        }

        public async Task<PagedResult<ErrorLogListItemDto>> SearchAsync(ErrorLogFilter filter, CancellationToken ct = default)
        {
            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 200);

            var (items, total) = await _repo.SearchAsync(filter with { Page = page, PageSize = pageSize }, ct);

            var dto = items.Select(MapList).ToList();
            return new PagedResult<ErrorLogListItemDto>(dto, page, pageSize, total);
        }

        private static ErrorLogListItemDto MapList(ApiErrorLog x) => new(
            x.Id, x.CreatedAtUtc, x.TraceId, x.StatusCode, x.ErrorCode, x.ErrorMessage,
            x.RequestPath, x.HttpMethod, x.UserId);

        private static ErrorLogDetailDto MapDetail(ApiErrorLog x) => new(
            x.Id, x.CreatedAtUtc, x.TraceId, x.StatusCode, x.ErrorCode, x.ErrorMessage,
            x.ExceptionType, x.ExceptionMessage, x.StackTrace,
            x.RequestPath, x.HttpMethod, x.QueryString, x.UserId, x.EnvironmentName);
    }
}
