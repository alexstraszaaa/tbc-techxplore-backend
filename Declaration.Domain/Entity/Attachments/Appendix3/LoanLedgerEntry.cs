namespace Declaration.Domain.Entity.Attachments.Appendix3
{
    public class LoanLedgerEntry
    {
        public int Id { get; set; }

        // Last month's ending balance (= beginning of this month)
        public decimal OpeningBalance { get; set; }

        // Growth this month
        public decimal Increase { get; set; }

        // Including revaluation
        public decimal IncreaseFromRevaluation { get; set; }

        // Reduction this month
        public decimal Decrease { get; set; }

        // Including revaluation
        public decimal DecreaseFromRevaluation { get; set; }

        // Final balance
        public decimal ClosingBalance =>
            OpeningBalance + Increase - Decrease;
    }
}
