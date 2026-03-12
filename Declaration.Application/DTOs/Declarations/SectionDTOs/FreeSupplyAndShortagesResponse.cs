namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    public record FreeSupplyAndShortagesResponse(
    decimal InventoryShortage,
    decimal OtherFreeSupply,
    decimal Total // computed
    );
}
