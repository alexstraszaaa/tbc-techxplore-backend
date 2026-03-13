namespace Declaration.Application.DTOs.Errors
{
    /// <summary>Basic error response payload.</summary>
    public sealed class ErrorResponse
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
