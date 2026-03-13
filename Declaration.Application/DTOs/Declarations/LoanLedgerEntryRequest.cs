namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Loan ledger line.</summary>
    public record LoanLedgerEntryRequest(
    decimal OpeningBalance,
    decimal Increase,
    decimal IncreaseFromRevaluation,
    decimal Decrease,
    decimal DecreaseFromRevaluation
);
}
