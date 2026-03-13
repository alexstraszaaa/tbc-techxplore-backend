namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Update free supply and shortages section.</summary>
    public record UpdateFreeSupplyAndShortagesRequest(
    decimal InventoryAndFixedAssetShortage,
    decimal OtherFreeSupplyOrCashTransfer
);
}
