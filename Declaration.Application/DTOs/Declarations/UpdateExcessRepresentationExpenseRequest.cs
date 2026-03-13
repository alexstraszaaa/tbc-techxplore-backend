namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateExcessRepresentationExpenseRequest(
        int DeclarationId,
        decimal ActualRepresentationExpense,
        decimal AnnualSalaryFund,
        decimal AnnualRevenue
    );
}
