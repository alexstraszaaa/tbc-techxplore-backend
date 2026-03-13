namespace Declaration.Domain.Entity.Attachments.Appendix1.Part6
{
    public class InternationalCompanyDistributionYear
    {
        public int Id { get; set; }
        public int InternationalCompanyDistributionId { get; set; }

        // Col.1
        public int CalendarYear { get; set; }
        // Col.2
        public decimal NetProfit { get; set; }
        // Col.3
        public decimal DistributedDividend { get; set; }
        // Col.4
        public decimal ExpenseIncurred { get; set; }

        // Col.5 — Amount by which distributed profits are reduced
        public decimal TaxableDistributionAmount { get; set; }

        // Col.6 — Amount of distributed profit subject to profit tax
        public decimal DistributionReductionAmount { get; set; }
    }
}
