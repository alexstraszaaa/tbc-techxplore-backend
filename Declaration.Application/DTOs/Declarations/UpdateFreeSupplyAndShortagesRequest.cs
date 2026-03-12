namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateFreeSupplyAndShortagesRequest(
    int DeclarationId,
    decimal InventoryShortage,
    decimal OtherFreeSupply
);
}
