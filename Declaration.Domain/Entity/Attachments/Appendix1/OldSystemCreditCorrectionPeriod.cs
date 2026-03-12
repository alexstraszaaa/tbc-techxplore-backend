namespace Declaration.Domain.Entity.Attachments.Appendix1
{
    public class OldSystemCreditCorrectionPeriod
    {
        public int Id { get; set; }
        public int OldSystemCreditCorrectionId { get; set; }

        // Reporting period
        public int PeriodMonth { get; set; }
        public int PeriodYear { get; set; }

        // 25.1
        public decimal Line25_1_Amount { get; set; }

        // 16.1.1
        public decimal Line16_1_1_Amount { get; set; }
    }
}
