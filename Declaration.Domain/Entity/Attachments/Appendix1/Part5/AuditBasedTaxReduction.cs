namespace Declaration.Domain.Entity.Attachments.Appendix1.Part5
{
    // Appendix 1^5
    public class AuditBasedTaxReduction
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // Tax claim number
        public string TaxDemandNumber { get; set; }

        // Tax claim date
        public DateTime TaxDemandDate { get; set; }

        // Taxable amount for which the corresponding profit tax is subject to reduction (refund)
        public decimal AuditedTaxableAmount { get; set; }
    }
}
