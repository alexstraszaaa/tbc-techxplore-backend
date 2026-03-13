namespace Declaration.Application.DTOs.Login
{
    public class LoginResponse
    {
        /// <summary>Login token payload.</summary>
        /// <param name="AccessToken">JWT access token.</param>
        public string AccessToken { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
