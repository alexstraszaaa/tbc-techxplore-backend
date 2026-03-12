using Declaration.Application.DTOs.Declarations;
using FluentValidation;

namespace Declaration.Application.Validators
{
    public class UpdateLoanAndCapitalLedgerRequestValidator : AbstractValidator<UpdateLoanAndCapitalLedgerRequest>
    {
        public UpdateLoanAndCapitalLedgerRequestValidator()
        {
            RuleFor(x => x.DeclarationId).GreaterThan(0);

            RuleFor(x => x.LoansGranted).SetValidator(new LoanLedgerEntryRequestValidator());
            RuleFor(x => x.LoansReceived).SetValidator(new LoanLedgerEntryRequestValidator());
            RuleFor(x => x.CompanyCapital).SetValidator(new CapitalLedgerEntryRequestValidator());
            RuleFor(x => x.CapitalInOtherCompany).SetValidator(new CapitalLedgerEntryRequestValidator());
        }
    }

    public class LoanLedgerEntryRequestValidator : AbstractValidator<LoanLedgerEntryRequest>
    {
        public LoanLedgerEntryRequestValidator()
        {
            RuleFor(x => x.OpeningBalance).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Increase).GreaterThanOrEqualTo(0);
            RuleFor(x => x.IncreaseFromRevaluation).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Decrease).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DecreaseFromRevaluation).GreaterThanOrEqualTo(0);

            RuleFor(x => x.IncreaseFromRevaluation)
                .LessThanOrEqualTo(x => x.Increase)
                .WithMessage("Revaluation cannot exceed total increase.");

            RuleFor(x => x.DecreaseFromRevaluation)
                .LessThanOrEqualTo(x => x.Decrease)
                .WithMessage("Revaluation cannot exceed total decrease.");
        }
    }

    public class CapitalLedgerEntryRequestValidator : AbstractValidator<CapitalLedgerEntryRequest>
    {
        public CapitalLedgerEntryRequestValidator()
        {
            RuleFor(x => x.OpeningBalance).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Increase).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Decrease).GreaterThanOrEqualTo(0);
        }
    }
}
