namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    public record LoanLedgerEntryResponse(
    decimal OpeningBalance,
    decimal Increase,
    decimal IncreaseFromRevaluation,
    decimal Decrease,
    decimal DecreaseFromRevaluation,
    decimal ClosingBalance // computed
);
}
