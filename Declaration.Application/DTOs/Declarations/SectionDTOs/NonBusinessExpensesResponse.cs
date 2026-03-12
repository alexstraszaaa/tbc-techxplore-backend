namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    public record NonBusinessExpensesResponse(
    decimal UndocumentedExpense,
    decimal ExpenseWithoutBusinessPurpose,
    decimal OtherNonBusinessExpense,
    decimal Total // computed
);
}
