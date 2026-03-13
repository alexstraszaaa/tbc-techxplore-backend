namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateFreeSupplyAndShortagesRequest(
    decimal InventoryAndFixedAssetShortage,
    decimal OtherFreeSupplyOrCashTransfer
);
}
