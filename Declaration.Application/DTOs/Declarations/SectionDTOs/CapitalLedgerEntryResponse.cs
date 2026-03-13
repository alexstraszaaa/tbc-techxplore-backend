namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Capital ledger entry with computed closing balance.</summary>
    public record CapitalLedgerEntryResponse(
     decimal OpeningBalance,
     decimal Increase,
     decimal Decrease,
     decimal ClosingBalance // computed
 );

}
