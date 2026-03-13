namespace Declaration.Application.DTOs.Declarations
{
    public record LoanLedgerEntryRequest(
    decimal OpeningBalance,
    decimal Increase,
    decimal IncreaseFromRevaluation,
    decimal Decrease,
    decimal DecreaseFromRevaluation
);
}
