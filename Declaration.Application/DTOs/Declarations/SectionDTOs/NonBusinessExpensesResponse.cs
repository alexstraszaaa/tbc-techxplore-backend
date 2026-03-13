namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Non-business expenses section values.</summary>
    public record NonBusinessExpensesResponse(
    decimal UndocumentedExpense,
    decimal ExpenseWithoutBusinessPurpose,
    decimal OtherNonBusinessExpense,
    decimal Total // computed
);
}
