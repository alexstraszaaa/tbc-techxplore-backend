namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Update non-business expenses section.</summary>
    public record UpdateNonBusinessExpensesRequest(
    decimal UndocumentedExpense,
    decimal ExpenseWithoutBusinessPurpose,
    decimal OtherNonBusinessExpense
);
}
