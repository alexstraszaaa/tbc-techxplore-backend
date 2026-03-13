using Declaration.Application.DTOs.Declarations;
using FluentValidation;


namespace Declaration.Application.Validators
{
    public class UpdateProfitDistributionRequestValidator : AbstractValidator<UpdateProfitDistributionRequest>
    {
        public UpdateProfitDistributionRequestValidator()
        {
            RuleFor(x => x.DeclarationId).GreaterThan(0);
            RuleFor(x => x.DividendFromPreReformEarnings).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DividendAfterSpecialStatusLoss).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DividendFromInternationalCompanyStatus).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DividendFromInvestmentCompanyToNonResident).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PermanentEstablishmentProfitWithdrawal).GreaterThanOrEqualTo(0);

            // Transfer pricing — if any one is provided, all must be provided
            When(x => x.TP_RelatedParty_MarketPriceExceedsRevenue.HasValue ||
                      x.TP_RelatedParty_ExpenseExceedsMarketPrice.HasValue ||
                      x.TP_ExemptParty_MarketPriceExceedsRevenue.HasValue ||
                      x.TP_ExemptParty_ExpenseExceedsMarketPrice.HasValue ||
                      x.TP_ControlledTransactionCorrection.HasValue, () =>
                      {
                          RuleFor(x => x.TP_RelatedParty_MarketPriceExceedsRevenue).GreaterThanOrEqualTo(0);
                          RuleFor(x => x.TP_RelatedParty_ExpenseExceedsMarketPrice).GreaterThanOrEqualTo(0);
                          RuleFor(x => x.TP_ExemptParty_MarketPriceExceedsRevenue).GreaterThanOrEqualTo(0);
                          RuleFor(x => x.TP_ExemptParty_ExpenseExceedsMarketPrice).GreaterThanOrEqualTo(0);
                          RuleFor(x => x.TP_ControlledTransactionCorrection).GreaterThanOrEqualTo(0);
                      });
        }
    }
}
