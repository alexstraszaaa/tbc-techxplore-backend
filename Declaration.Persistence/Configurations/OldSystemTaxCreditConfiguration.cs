using Declaration.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Persistence.Configurations
{
    public class OldSystemTaxCreditConfiguration : IEntityTypeConfiguration<OldSystemTaxCredit>
    {
        public void Configure(EntityTypeBuilder<OldSystemTaxCredit> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Ignore(x => x.CreditableAmount);
        }
    }
}
