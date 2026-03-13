namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Update excess representation expense section.</summary>
    public record UpdateExcessRepresentationExpenseRequest(
        decimal ActualRepresentationExpense,
        decimal AnnualSalaryFund,
        decimal AnnualRevenue
    );
}
