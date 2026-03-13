namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Update profit distribution section.</summary>
    public record UpdateProfitDistributionRequest(
    decimal DividendFromPreReformEarnings,
    decimal DividendAfterSpecialStatusLoss,
    decimal DividendFromInternationalCompanyStatus,
    decimal DividendFromInvestmentCompanyToNonResident,
    decimal PermanentEstablishmentProfitWithdrawal,

    // Transfer pricing — all null means section not applicable
    decimal? TP_RelatedParty_MarketPriceExceedsRevenue,
    decimal? TP_RelatedParty_ExpenseExceedsMarketPrice,
    decimal? TP_ExemptParty_MarketPriceExceedsRevenue,
    decimal? TP_ExemptParty_ExpenseExceedsMarketPrice,
    decimal? TP_ControlledTransactionCorrection
);
}
