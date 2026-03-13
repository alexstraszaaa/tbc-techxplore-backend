namespace Declaration.Domain.Entity
{
    // Withdrawing profits from the company
    // section 16
    public class ProfitDistribution
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // Dividend

        // 16.1.1 — from pre-2017 retained earnings
        // (for insurance orgs: pre-2024 earnings)
        public decimal DividendFromPreReformEarnings { get; set; }

        // 16.1.2 — distributed after losing Article 309(94) special status
        public decimal DividendAfterSpecialStatusLoss { get; set; }

        // 16.1.3 — distributed within scope of International Company status
        public decimal DividendFromInternationalCompanyStatus { get; set; }

        // 16.1.4 — Investment Company → non-resident or individual
        public decimal DividendFromInvestmentCompanyToNonResident { get; set; }

        // 16.1 computed
        public decimal TotalDividend =>
            DividendFromPreReformEarnings +
            DividendAfterSpecialStatusLoss +
            DividendFromInternationalCompanyStatus +
            DividendFromInvestmentCompanyToNonResident;

        // 16.2

        // Non-resident permanent establishment withdrawing profit to parent
        public decimal PermanentEstablishmentProfitWithdrawal { get; set; }

        // 16 computed
        public decimal TotalDistributed =>
            TotalDividend + PermanentEstablishmentProfitWithdrawal;

        // 16.3–16.5 Transfer pricing (null = not applicable)
        public TransferPricingAdjustments? TransferPricing
        {
            get; set;
        }

        // Transfer pricing - if null = "not applicable for this client"
        // Price > Income -> Difference
        public decimal? TransferPricing_RelatedParty_MarketPriceExceedsRevenue { get; set; } // 16.3.1
        // Cost > Sales price -> Difference
        public decimal? TransferPricing_RelatedParty_ExpenseExceedsMarketPrice { get; set; } // 16.3.2
        // Price > Income
        public decimal? TransferPricing_ExemptParty_MarketPriceExceedsRevenue { get; set; } // 16.4.1
        // Cost > Price
        public decimal? TransferPricing_ExemptParty_ExpenseExceedsMarketPrice { get; set; } // 16.4.2

        public decimal? TransferPricing_ControlledTransactionCorrection { get; set; } // 16.5
        // General total
        public decimal TransferPricingTotal =>
            (TransferPricing_RelatedParty_MarketPriceExceedsRevenue ?? 0) +
            (TransferPricing_RelatedParty_ExpenseExceedsMarketPrice ?? 0) +
            (TransferPricing_ExemptParty_MarketPriceExceedsRevenue ?? 0) +
            (TransferPricing_ExemptParty_ExpenseExceedsMarketPrice ?? 0) +
            (TransferPricing_ControlledTransactionCorrection ?? 0);
    }
}
