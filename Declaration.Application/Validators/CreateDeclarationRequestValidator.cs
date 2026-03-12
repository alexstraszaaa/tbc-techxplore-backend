
using Declaration.Application.DTOs.Declarations;
using FluentValidation;

namespace Declaration.Application.Validators
{
    public sealed class CreateDeclarationRequestValidator : AbstractValidator<CreateDeclarationRequest>
    {
        public CreateDeclarationRequestValidator()
        {
            RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("CompanyId must be valid.");

            RuleFor(x => x.Month)
                .InclusiveBetween(1, 12).WithMessage("Month must be between 1 and 12.");

            RuleFor(x => x.Year)
                .InclusiveBetween(2017, 2100).WithMessage("Year must be 2017 or later.");
        }
    }

}
