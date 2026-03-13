using Declaration.Application.DTOs.Declarations;
using FluentValidation;

namespace Declaration.Application.Validators
{
    public class UpdateNonBusinessExpensesRequestValidator : AbstractValidator<UpdateNonBusinessExpensesRequest>
    {
        public UpdateNonBusinessExpensesRequestValidator()
        {
            RuleFor(x => x.DeclarationId).GreaterThan(0);
            RuleFor(x => x.UndocumentedExpense).GreaterThanOrEqualTo(0);
            RuleFor(x => x.ExpenseWithoutBusinessPurpose).GreaterThanOrEqualTo(0);
            RuleFor(x => x.OtherNonBusinessExpense).GreaterThanOrEqualTo(0);
        }
    }
}
