namespace Declaration.Application.DTOs.Errors
{
    /// <summary>Standard API error response.</summary>
    public sealed class ApiErrorResponse
    {
        /// <example>forbidden</example>
        public string Code { get; set; } = string.Empty;

        /// <example>You do not have access to this company.</example>
        public string Message { get; set; } = string.Empty;

        public Dictionary<string, string[]>? Errors { get; set; }

        /// <example>00-abc-xyz-01</example>
        public string? TraceId { get; set; }
    }
}
