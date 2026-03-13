namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Loan ledger entry with computed closing balance.</summary>
    public record LoanLedgerEntryResponse(
    decimal OpeningBalance,
    decimal Increase,
    decimal IncreaseFromRevaluation,
    decimal Decrease,
    decimal DecreaseFromRevaluation,
    decimal ClosingBalance // computed
);
}
