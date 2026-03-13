namespace Declaration.Domain.Entity
{
    public class TaxComputation
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // based on Company Tax Status
        public decimal TaxRate { get; set; }  // e.g. 0.15m or 0.05m

        // 21 Total taxable object
        // = ProfitDistribution.TotalDistributedProfit
        //   + TransferPricing.Total
        //   + NonBusinessExpenses.Total
        //   + PaymentsToExemptParties.Total
        //   + FreeSupplyAndShortages.Total
        //   + ExcessRepresentationExpense.ExcessAmount
        public decimal TotalTaxableBase { get; set; }

        // 22 Profit distribution, expenses incurred, distribution made
        public decimal ExemptDistributions { get; set; }

        // 23 = 21 − 22
        public decimal NetTaxableAmount { get; set; }

        // 24 = 23 × 15/85 as base
        public decimal GrossTaxLiability { get; set; }

        // 25.1 | ≤ 16.1.1 × 15/85
        public decimal CreditFromOldSystem { get; set; }

        // 25.2 Foreign
        public decimal CreditFromForeignTax { get; set; }

        // 25.3 | ≤ 16.1.2 × 15/85
        public decimal CreditFromArticle309 { get; set; }

        // 25 Total
        public decimal TotalCredits =>
            CreditFromOldSystem + CreditFromForeignTax + CreditFromArticle309;

        // 26 = 24 − 25
        // can be nagetive due to overpaid credits
        public decimal TaxAfterCredits { get; set; }

        // 27.1 Amount paid during the reporting period as a result of the provision of the right/demand to participate in the capital of a purchased debt security
        public decimal RecoveredFromSecurityOrClaimSale { get; set; }

        // 27.2 Return of loan/advance or services received in exchange for an advance
        public decimal RecoveredFromLoanOrAdvanceReturn { get; set; }

        // 27.3
        public decimal RecoveredFromDepositGuaranteeRelease { get; set; }

        // 27.4
        public decimal RecoveredFromAuditCorrection { get; set; }

        // 27 Reduced (refundable) profit tax ((27.1 + 27.2 + 27.3 + 27.4) / 0.85 * 15%)
        public decimal TotalTaxReduction { get; set; }

        // 28 Profit tax due = max(0, 26 − 27)
        public decimal TaxDue { get; set; }

        // 29 Refundable profit tax = max(0, 27 − 26)
        public decimal TaxRefund { get; set; }
    }
}
