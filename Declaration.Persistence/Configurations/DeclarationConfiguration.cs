using Declaration.Domain.Entity;
using Declaration.Domain.Entity.Attachments.Appendix1.Part5;
using Declaration.Domain.Entity.Attachments.Appendix3;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Persistence.Configurations
{
    public class DeclarationConfiguration : IEntityTypeConfiguration<TaxDeclaration>
    {
        public void Configure(EntityTypeBuilder<TaxDeclaration> builder)
        {
            builder.HasKey(d => d.Id);

            // Required 1:1 relationships
            builder.HasOne(d => d.ProfitDistribution)
                .WithOne(p => p.TaxDeclaration)
                .HasForeignKey<ProfitDistribution>(p => p.TaxDeclarationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(d => d.NonBusinessExpenses)
                .WithOne(p => p.TaxDeclaration)
                .HasForeignKey<NonBusinessExpenses>(p => p.TaxDeclarationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(d => d.PaymentsToExemptParties)
                .WithOne(p => p.TaxDeclaration)
                .HasForeignKey<PaymentsToExemptParties>(p => p.TaxDeclarationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(d => d.FreeSupplyAndShortages)
                .WithOne(p => p.TaxDeclaration)
                .HasForeignKey<FreeSupplyAndShortages>(p => p.TaxDeclarationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(d => d.ExcessRepresentationExpense)
                .WithOne(p => p.TaxDeclaration)
                .HasForeignKey<ExcessRepresentationExpense>(p => p.TaxDeclarationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(d => d.TaxComputation)
                .WithOne(p => p.TaxDeclaration)
                .HasForeignKey<TaxComputation>(p => p.TaxDeclarationId)
                .OnDelete(DeleteBehavior.NoAction);

            // Optional 1:1 relationships
            builder.HasOne(d => d.OldSystemTaxCredit)
                .WithOne(p => p.TaxDeclaration)
                .HasForeignKey<OldSystemTaxCredit>(p => p.TaxDeclarationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(d => d.AuditBasedTaxReduction)
                .WithOne(p => p.TaxDeclaration)
                .HasForeignKey<AuditBasedTaxReduction>(p => p.TaxDeclarationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(d => d.GamblingTaxComputation)
                .WithOne(p => p.TaxDeclaration)
                .HasForeignKey<GamblingTaxComputation>(p => p.TaxDeclarationId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            // 1:N
            builder.HasMany(d => d.OldSystemTaxCreditCorrections)
                .WithOne(c => c.TaxDeclaration)
                .HasForeignKey(c => c.TaxDeclarationId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
