namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Capital ledger line.</summary>
    public record CapitalLedgerEntryRequest(
        decimal OpeningBalance,
        decimal Increase,
        decimal Decrease
    );
}
