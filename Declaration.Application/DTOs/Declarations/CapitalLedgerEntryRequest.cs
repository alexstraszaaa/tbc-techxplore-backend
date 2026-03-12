namespace Declaration.Application.DTOs.Declarations
{
    public record CapitalLedgerEntryRequest(
        decimal OpeningBalance,
        decimal Increase,
        decimal Decrease
    );
}
