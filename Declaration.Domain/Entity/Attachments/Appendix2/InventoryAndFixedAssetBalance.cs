namespace Declaration.Domain.Entity.Attachments.Appendix2
{
    public class InventoryAndFixedAssetBalance
    {
        // Appendix 2
        public int Id { get; set; }
        public int DeclarationId { get; set; }

        // Balance of inventory at the end of the year
        public decimal InventoryBalanceAtYearEnd { get; set; }

        // Balance of major assets at the end of the year
        public decimal FixedAssetBalanceAtYearEnd { get; set; }
    }
}
