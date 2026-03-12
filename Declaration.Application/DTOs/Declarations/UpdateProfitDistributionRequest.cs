namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateProfitDistributionRequest(
    int DeclarationId,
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
