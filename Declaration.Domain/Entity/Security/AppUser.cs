using Microsoft.AspNetCore.Identity;

namespace Declaration.Domain.Entity.Security
{
    public sealed class AppUser : IdentityUser<Guid>
    {
        public string FullName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
