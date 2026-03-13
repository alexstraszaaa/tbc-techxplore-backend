
namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Excess representation expense section values.</summary>
    public record ExcessRepresentationExpenseResponse(
    decimal ActualRepresentationExpense,
    decimal AnnualSalaryFund,
    decimal AnnualRevenue,
    decimal AllowedLimit, // computed
    decimal ExcessAmount // computed = Col.20
);
}
