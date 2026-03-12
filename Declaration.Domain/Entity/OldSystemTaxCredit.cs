namespace Declaration.Domain.Entity
{
    public class OldSystemTaxCredit
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // Col.1 = 16.1.1
        public decimal TaxableDividendAmount { get; set; }

        // Col.2 — 2008–2017
        public decimal TaxPaidInOldSystem { get; set; }

        // Col.3 — 2008–2017 Net profit
        public decimal NetProfitInOldSystem { get; set; }

        // Col.4
        public decimal SharesTransferredInLieuOfDividend { get; set; }

        // Col.5 = Col.1 × Col.2 ÷ (Col.3 − Col.4)
        public decimal CreditableAmount =>
            (NetProfitInOldSystem - SharesTransferredInLieuOfDividend) == 0
                ? 0
                : Math.Round(
                    TaxableDividendAmount * TaxPaidInOldSystem /
                    (NetProfitInOldSystem - SharesTransferredInLieuOfDividend),
                    2);
    }
}
