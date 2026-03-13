namespace Declaration.Domain.Entity.Attachments.Appendix3
{
    public class LoanAndCapitalLedger
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // Appendix 3 — 4 rows, each is a LedgerEntry
        public int LoansGrantedId { get; set; }
        public LoanLedgerEntry LoansGranted { get; set; }

        public int LoansReceivedId { get; set; }
        public LoanLedgerEntry LoansReceived { get; set; }

        public int CompanyCapitalId { get; set; }
        public CapitalLedgerEntry CompanyCapital { get; set; }

        public int CapitalInOtherCompanyId { get; set; }
        public CapitalLedgerEntry CapitalInOtherCompany { get; set; }
    }
}
