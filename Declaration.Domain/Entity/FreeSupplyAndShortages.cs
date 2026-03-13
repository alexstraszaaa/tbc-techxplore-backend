namespace Declaration.Domain.Entity
{
    // Section 19
    public class FreeSupplyAndShortages
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        public decimal InventoryAndFixedAssetShortage { get; set; }  // 19.1
        public decimal OtherFreeSupplyOrCashTransfer { get; set; }    // 19 other Free delivery / money transfer

        // Section 19 Total
        public decimal Total => InventoryAndFixedAssetShortage + OtherFreeSupplyOrCashTransfer;
    }
}
