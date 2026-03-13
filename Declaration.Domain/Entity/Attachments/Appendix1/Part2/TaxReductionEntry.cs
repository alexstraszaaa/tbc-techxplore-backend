namespace Declaration.Domain.Entity.Attachments.Appendix1.Part2
{
    // Appendix 1^2
    public class TaxReductionEntry
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }

        // Period in which tax was paid
        public int TaxedPeriodMonth { get; set; }
        public int TaxedPeriodYear { get; set; }

        // The relevant declaration column in which the amount was taxed (18.1.3, 18.1.4, 18.3, ect...)
        public string DeclarationLineReference { get; set; }

        // Taxable amount, the corresponding profit tax of which is also subject to reduction (refund)
        public decimal TaxedAmount { get; set; }
    }
}
