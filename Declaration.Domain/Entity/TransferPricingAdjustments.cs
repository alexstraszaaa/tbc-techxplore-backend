namespace Declaration.Domain.Entity
{
    // section 16
    // Owned
    public class TransferPricingAdjustments
    {
        public int Id { get; set; }
        public int ProfitDistributionId { get; set; }

        // Price > Income -> Difference
        public decimal RelatedParty_MarketPriceExceedsRevenue { get; set; } // 16.3.1

        // Cost > Sales price -> Difference
        public decimal RelatedParty_ExpenseExceedsMarketPrice { get; set; } // 16.3.2

        public decimal RelatedPartyTotal =>
        RelatedParty_MarketPriceExceedsRevenue +
        RelatedParty_ExpenseExceedsMarketPrice; // 16.3

        // Price > Income
        public decimal ExemptParty_MarketPriceExceedsRevenue { get; set; } // 16.4.1

        // Cost > Price
        public decimal ExemptParty_ExpenseExceedsMarketPrice { get; set; } // 16.4.2

        public decimal ExemptPartyTotal =>
            ExemptParty_MarketPriceExceedsRevenue +
            ExemptParty_ExpenseExceedsMarketPrice; // 16.4

        
        public decimal ControlledTransactionCorrection { get; set; } // 16.5

        // General total
        public decimal Total =>
            RelatedPartyTotal + ExemptPartyTotal + ControlledTransactionCorrection;
    }
}
