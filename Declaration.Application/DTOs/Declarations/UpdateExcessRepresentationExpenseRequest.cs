namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateExcessRepresentationExpenseRequest(
        decimal ActualRepresentationExpense,
        decimal AnnualSalaryFund,
        decimal AnnualRevenue
    );
}
