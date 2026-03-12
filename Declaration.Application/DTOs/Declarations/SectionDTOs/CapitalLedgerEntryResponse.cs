namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    public record CapitalLedgerEntryResponse(
     decimal OpeningBalance,
     decimal Increase,
     decimal Decrease,
     decimal ClosingBalance // computed
 );

}
