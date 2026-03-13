using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Domain.Entity.Error
{
    public class ApiErrorLog
    {
        public long Id { get; set; }
        public DateTime CreatedAtUtc { get; set; }

        public string TraceId { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public string ErrorCode { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        public string? ExceptionType { get; set; }
        public string? ExceptionMessage { get; set; }
        public string? StackTrace { get; set; }

        public string? RequestPath { get; set; }
        public string? HttpMethod { get; set; }
        public string? QueryString { get; set; }
        public string? UserId { get; set; }
        public string? EnvironmentName { get; set; }
    }
}
