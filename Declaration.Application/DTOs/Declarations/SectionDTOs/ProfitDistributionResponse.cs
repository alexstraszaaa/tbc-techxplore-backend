namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Profit distribution section values.</summary>
    public record ProfitDistributionResponse(
    decimal DividendFromPreReformEarnings,
    decimal DividendAfterSpecialStatusLoss,
    decimal DividendFromInternationalCompanyStatus,
    decimal DividendFromInvestmentCompanyToNonResident,
    decimal TotalDividend, // computed
    decimal PermanentEstablishmentProfitWithdrawal,
    decimal TotalDistributed, // computed
    decimal? TP_RelatedParty_MarketPriceExceedsRevenue,
    decimal? TP_RelatedParty_ExpenseExceedsMarketPrice,
    decimal? TP_ExemptParty_MarketPriceExceedsRevenue,
    decimal? TP_ExemptParty_ExpenseExceedsMarketPrice,
    decimal? TP_ControlledTransactionCorrection,
    decimal TransferPricingTotal // computed
);
}
