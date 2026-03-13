using Declaration.Application.DTOs.Errors;
using Declaration.Application.Interfaces.Repositories;
using Declaration.Domain.Entity.Error;
using Declaration.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Infrastructure.Repositories.Errors
{
    public sealed class ErrorLogRepository : IErrorLogRepository
    {
        private readonly DeclarationManagementContext _context;

        public ErrorLogRepository(DeclarationManagementContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ApiErrorLog log, CancellationToken ct = default)
            => await _context.ApiErrorLogs.AddAsync(log, ct);

        public async Task<ApiErrorLog?> GetByIdAsync(long id, CancellationToken ct = default)
            => await _context.ApiErrorLogs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task<ApiErrorLog?> GetByTraceIdAsync(string traceId, CancellationToken ct = default)
            => await _context.ApiErrorLogs.AsNoTracking()
                .OrderByDescending(x => x.CreatedAtUtc)
                .FirstOrDefaultAsync(x => x.TraceId == traceId, ct);

        public async Task<(IReadOnlyList<ApiErrorLog> Items, int TotalCount)> SearchAsync(ErrorLogFilter f, CancellationToken ct = default)
        {
            var page = Math.Max(1, f.Page);
            var pageSize = Math.Clamp(f.PageSize, 1, 200);

            IQueryable<ApiErrorLog> q = _context.ApiErrorLogs.AsNoTracking();

            if (f.FromUtc is not null) q = q.Where(x => x.CreatedAtUtc >= f.FromUtc.Value);
            if (f.ToUtc is not null) q = q.Where(x => x.CreatedAtUtc <= f.ToUtc.Value);
            if (f.StatusCode is not null) q = q.Where(x => x.StatusCode == f.StatusCode.Value);
            if (!string.IsNullOrWhiteSpace(f.ErrorCode)) q = q.Where(x => x.ErrorCode == f.ErrorCode);
            if (!string.IsNullOrWhiteSpace(f.PathContains)) q = q.Where(x => x.RequestPath != null && x.RequestPath.Contains(f.PathContains));
            if (!string.IsNullOrWhiteSpace(f.UserId)) q = q.Where(x => x.UserId == f.UserId);
            if (!string.IsNullOrWhiteSpace(f.TraceId)) q = q.Where(x => x.TraceId == f.TraceId);

            var total = await q.CountAsync(ct);

            var items = await q.OrderByDescending(x => x.CreatedAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }
    }
}
