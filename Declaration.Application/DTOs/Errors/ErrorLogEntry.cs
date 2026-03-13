using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Application.DTOs.Errors
{
    public sealed record ErrorLogEntry(
        string TraceId,
        int StatusCode,
        string ErrorCode,
        string ErrorMessage,
        string? ExceptionType,
        string? ExceptionMessage,
        string? StackTrace,
        string? RequestPath,
        string? HttpMethod,
        string? QueryString,
        string? UserId,
        string? EnvironmentName);
}
