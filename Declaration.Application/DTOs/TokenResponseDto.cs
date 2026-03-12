namespace Declaration.Application.DTOs
{
    public class TokenResponseDto
    {
        public string AccessToken{ get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
