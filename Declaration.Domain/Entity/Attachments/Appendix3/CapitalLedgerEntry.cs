namespace Declaration.Domain.Entity.Attachments.Appendix3
{
    public class CapitalLedgerEntry
    {
        public int Id { get; set; }

        public decimal OpeningBalance { get; set; }
        public decimal Increase { get; set; }
        public decimal Decrease { get; set; }
        public decimal ClosingBalance =>
            OpeningBalance + Increase - Decrease;
    }
}
