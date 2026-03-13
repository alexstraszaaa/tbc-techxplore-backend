namespace Declaration.Domain.Entity.Attachments.Appendix1.Part4
{
    public class Article309CorrectionPeriod
    {
        public int Id { get; set; }
        public int Article309CreditCorrectionId { get; set; }

        public int PeriodMonth { get; set; }
        public int PeriodYear { get; set; }

        public decimal Line25_3_Amount { get; set; }
        public decimal Line16_1_2_Amount { get; set; }
    }
}
