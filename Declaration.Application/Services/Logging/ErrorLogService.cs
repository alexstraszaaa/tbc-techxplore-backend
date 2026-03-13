using Declaration.Application.DTOs.Errors;
using Declaration.Application.Interfaces.Access;
using Declaration.Application.Interfaces.Repositories;
using Declaration.Application.Interfaces.Services.Logging;
using Declaration.Domain.Entity.Error;

namespace Declaration.Application.Services.Logging
{
    public sealed class ErrorLogService : IErrorLogService
    {
        private const int MaxTraceId = 128;
        private const int MaxCode = 64;
        private const int MaxErrorMessage = 2048;
        private const int MaxExceptionType = 512;
        private const int MaxExceptionMessage = 4000;
        private const int MaxStackTrace = 8000;
        private const int MaxPath = 512;
        private const int MaxMethod = 16;
        private const int MaxQuery = 2048;
        private const int MaxUserId = 128;
        private const int MaxEnvironment = 64;

        private readonly IErrorLogRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public ErrorLogService(IErrorLogRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task LogAsync(ErrorLogEntry entry, CancellationToken ct = default)
        {
            var log = new ApiErrorLog
            {
                CreatedAtUtc = DateTime.UtcNow,
                TraceId = Cut(entry.TraceId, MaxTraceId) ?? string.Empty,
                StatusCode = entry.StatusCode,
                ErrorCode = Cut(entry.ErrorCode, MaxCode) ?? string.Empty,
                ErrorMessage = Cut(entry.ErrorMessage, MaxErrorMessage) ?? string.Empty,
                ExceptionType = Cut(entry.ExceptionType, MaxExceptionType),
                ExceptionMessage = Cut(entry.ExceptionMessage, MaxExceptionMessage),
                StackTrace = Cut(entry.StackTrace, MaxStackTrace),
                RequestPath = Cut(entry.RequestPath, MaxPath),
                HttpMethod = Cut(entry.HttpMethod, MaxMethod),
                QueryString = Cut(entry.QueryString, MaxQuery),
                UserId = Cut(entry.UserId, MaxUserId),
                EnvironmentName = Cut(entry.EnvironmentName, MaxEnvironment)
            };

            await _repo.AddAsync(log, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        // avoid storing too long data in db
        private static string? Cut(string? value, int max)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;
            return value.Length <= max ? value : value[..max];
        }
    }
}
