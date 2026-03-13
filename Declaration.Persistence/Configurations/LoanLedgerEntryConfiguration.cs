using Declaration.Domain.Entity.Attachments.Appendix3;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Persistence.Configurations
{
    public class LoanLedgerEntryConfiguration : IEntityTypeConfiguration<LoanLedgerEntry>
    {
        public void Configure(EntityTypeBuilder<LoanLedgerEntry> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Ignore(x => x.ClosingBalance);
        }
    }
}
