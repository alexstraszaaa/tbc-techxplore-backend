using Declaration.Application.DTOs.Errors;

namespace Declaration.Application.Interfaces.Services.Logging
{
    public interface IErrorLogService
    {
        Task LogAsync(ErrorLogEntry entry, CancellationToken ct = default);
    }
}
