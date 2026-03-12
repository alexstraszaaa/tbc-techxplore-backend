using Declaration.Domain.Entity.Attachments.Appendix3;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Persistence.Configurations
{
    public class LoanAndCapitalLedgerConfiguration : IEntityTypeConfiguration<LoanAndCapitalLedger>
    {
        public void Configure(EntityTypeBuilder<LoanAndCapitalLedger> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.TaxDeclaration)
                .WithOne(d => d.LoanAndCapitalLedger)
                .HasForeignKey<LoanAndCapitalLedger>(x => x.TaxDeclarationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.LoansGranted)
                .WithOne()
                .HasForeignKey<LoanAndCapitalLedger>(x => x.LoansGrantedId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.LoansReceived)
                .WithOne()
                .HasForeignKey<LoanAndCapitalLedger>(x => x.LoansReceivedId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.CompanyCapital)
                .WithOne()
                .HasForeignKey<LoanAndCapitalLedger>(x => x.CompanyCapitalId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.CapitalInOtherCompany)
                .WithOne()
                .HasForeignKey<LoanAndCapitalLedger>(x => x.CapitalInOtherCompanyId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
