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
        {
            await _context.ApiErrorLogs.AddAsync(log, ct);
        }

        public async Task<ApiErrorLog?> GetByTraceIdAsync(string traceId, CancellationToken ct = default)
        {
            return await _context.ApiErrorLogs
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAtUtc)
                .FirstOrDefaultAsync(x => x.TraceId == traceId, ct);
        }

        public async Task<IReadOnlyList<ApiErrorLog>> GetLatestAsync(int take = 50, CancellationToken ct = default)
        {
            return await _context.ApiErrorLogs
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAtUtc)
                .Take(take)
                .ToListAsync(ct);
        } 
    }
}
