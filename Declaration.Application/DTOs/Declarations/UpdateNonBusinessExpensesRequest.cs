namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateNonBusinessExpensesRequest(
    decimal UndocumentedExpense,
    decimal ExpenseWithoutBusinessPurpose,
    decimal OtherNonBusinessExpense
);
}
