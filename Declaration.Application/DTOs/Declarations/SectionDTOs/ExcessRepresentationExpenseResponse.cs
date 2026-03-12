
namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    public record ExcessRepresentationExpenseResponse(
    decimal ActualRepresentationExpense,
    decimal AnnualSalaryFund,
    decimal AnnualRevenue,
    decimal AllowedLimit, // computed
    decimal ExcessAmount // computed = Col.20
);
}
