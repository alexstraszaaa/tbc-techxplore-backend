namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateFreeSupplyAndShortagesRequest(
    int DeclarationId,
    decimal InventoryAndFixedAssetShortage,
    decimal OtherFreeSupplyOrCashTransfer
);
}
