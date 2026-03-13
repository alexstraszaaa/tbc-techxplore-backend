using Declaration.Domain.Enums;

namespace Declaration.Domain.Entity.Security
{
    public class CompanyIntegration
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public IntegrationProvider Provider { get; set; }

        public string ExternalSubject { get; set; } = string.Empty; // client/user id from provider
        public string AccessTokenEncrypted { get; set; } = string.Empty;
        public string RefreshTokenEncrypted { get; set; } = string.Empty;
        public DateTimeOffset? AccessTokenExpiresAtUtc { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
