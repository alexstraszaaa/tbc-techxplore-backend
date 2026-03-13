using Declaration.Domain.Entity.Attachments.Appendix1;
using Declaration.Domain.Entity.Attachments.Appendix1.Part5;
using Declaration.Domain.Entity.Attachments.Appendix3;
using Declaration.Domain.Enums;

namespace Declaration.Domain.Entity
{
    public class TaxDeclaration
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }

        public int Month { get; set; }
        public int Year { get; set; }
        public DeclarationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        // Core sections — always present
        public ProfitDistribution ProfitDistribution { get; set; }
        public NonBusinessExpenses NonBusinessExpenses { get; set; }
        public PaymentsToExemptParties PaymentsToExemptParties { get; set; }
        public FreeSupplyAndShortages FreeSupplyAndShortages { get; set; }
        public ExcessRepresentationExpense ExcessRepresentationExpense { get; set; }
        public LoanAndCapitalLedger LoanAndCapitalLedger { get; set; }
        public TaxComputation TaxComputation { get; set; }

        // Appendices — present only when relevant
        public OldSystemTaxCredit? OldSystemTaxCredit { get; set; }
        public List<OldSystemTaxCreditCorrection> OldSystemTaxCreditCorrections { get; set; } = [];
        public AuditBasedTaxReduction? AuditBasedTaxReduction { get; set; }

        // Optional — only for gambling operators
        public GamblingTaxComputation? GamblingTaxComputation { get; set; }
    }
}
