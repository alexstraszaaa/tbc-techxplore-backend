namespace Declaration.Domain.Entity.Attachments.Appendix1.Part4
{
    // Appendix 1^4, same as Appendix 1^1
    public class Article309CreditCorrection
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }

        public List<Article309CorrectionPeriod> PriorPeriods { get; set; }

        public decimal TotalTaxableDividend { get; set; }
        public decimal TaxPaidDuringPeriod { get; set; }
        public decimal NetProfitDuringPeriod { get; set; }
        public decimal SharesTransferredInLieuOfDividend { get; set; }

        public decimal CreditableAmount =>
            (NetProfitDuringPeriod - SharesTransferredInLieuOfDividend) == 0
                ? 0
                : Math.Round(
                    TotalTaxableDividend * TaxPaidDuringPeriod /
                    (NetProfitDuringPeriod - SharesTransferredInLieuOfDividend),
                    2);

        public decimal AdditionalCreditableAmount { get; set; }
    }
}
