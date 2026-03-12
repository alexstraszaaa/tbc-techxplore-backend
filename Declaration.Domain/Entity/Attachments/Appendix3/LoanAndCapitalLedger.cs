namespace Declaration.Domain.Entity.Attachments.Appendix3
{
    public class LoanAndCapitalLedger
    {
        public int Id { get; set; }
        public int DeclarationId { get; set; }

        public LoanLedgerEntry LoansGranted { get; set; }       // გაცემული სესხ(ებ)ი
        public LoanLedgerEntry LoansReceived { get; set; }      // მიღებული სესხ(ებ)ი
        public CapitalLedgerEntry CompanyCapital { get; set; }  // საწარმოს კაპიტალი
        public CapitalLedgerEntry CapitalInOtherCompany { get; set; } // სხვა საწ-ში კაპ.
    }
}
