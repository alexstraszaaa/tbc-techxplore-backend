namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Free supply and shortages section values.</summary>
    public record FreeSupplyAndShortagesResponse(
    decimal InventoryShortage,
    decimal OtherFreeSupply,
    decimal Total // computed
    );
}
