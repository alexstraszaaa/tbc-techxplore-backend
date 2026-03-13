using Declaration.Domain.Enums;

namespace Declaration.Domain.Entity.Security
{
    public sealed class UserCompanyMembership
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public int CompanyId { get; set; }
        public CompanyRole Role { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
