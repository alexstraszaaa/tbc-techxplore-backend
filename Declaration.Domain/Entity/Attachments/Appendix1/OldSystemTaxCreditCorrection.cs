namespace Declaration.Domain.Entity.Attachments.Appendix1
{
    public class OldSystemTaxCreditCorrection
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // Which previous declaration period is being corrected
        public int CorrectedPeriodMonth { get; set; }
        public int CorrectedPeriodYear { get; set; }

        // What was actually claimed as 25.1 in that period's declaration
        public decimal PreviouslyClaimed_Line25_1 { get; set; }

        // What 16.1.1 showed in that same period
        public decimal PreviousPeriod_Line16_1_1 { get; set; }
    }
}
