using Declaration.Domain.Entity.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Persistence.Configurations
{
    public class UserCompanyMembershipConfiguration : IEntityTypeConfiguration<UserCompanyMembership>
    {
        public void Configure(EntityTypeBuilder<UserCompanyMembership> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.UserId, x.CompanyId }).IsUnique();
            //builder.Property(x => x.Role).HasConversion<string>();
        }
    }
}
