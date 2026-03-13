namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateNonBusinessExpensesRequest(
    int DeclarationId,
    decimal UndocumentedExpense,
    decimal ExpenseWithoutBusinessPurpose,
    decimal OtherNonBusinessExpense
);
}
