namespace Declaration.Application.DTOs
{
    /// <summary>Login request payload.</summary>
    public class LoginRequest
    {
        /// <summary>User email address.</summary>
        /// <example>dev@company.com</example>
        public string Email { get; set; } = string.Empty;
        /// <summary>User password.</summary>
        /// <example>P@ssw0rd!</example>
        public string Password { get; set; } = string.Empty;
    }
}
