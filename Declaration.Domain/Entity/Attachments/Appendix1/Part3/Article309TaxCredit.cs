namespace Declaration.Domain.Entity.Attachments.Appendix1.Part3
{
    // Appendix 1^3
    public class Article309TaxCredit
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }

        // Col.1 = 16.1.2
        public decimal TaxableDividendAmount { get; set; }

        // Col.2
        public decimal TaxPaidDuringArticle309Period { get; set; }

        // Col.3
        public decimal NetProfitDuringArticle309Period { get; set; }

        // Col.4
        public decimal SharesTransferredInLieuOfDividend { get; set; }

        // Amount to be included - Col.5 (Col1 * Col.2 / (Col.3 - Col.4))
        public decimal CreditableAmount =>
            (NetProfitDuringArticle309Period - SharesTransferredInLieuOfDividend) == 0
                ? 0
                : Math.Round(
                    TaxableDividendAmount * TaxPaidDuringArticle309Period /
                    (NetProfitDuringArticle309Period - SharesTransferredInLieuOfDividend),
                    2);
    }
}
