namespace Declaration.Domain.Entity
{
    // Section 20
    public class ExcessRepresentationExpense
    {
        // Representation expenses exceeding the limit
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // Actual representational expense
        public decimal ActualRepresentationExpense { get; set; }

        public decimal AnnualSalaryFund { get; set; }

        // Annual income (P&L)
        public decimal AnnualRevenue { get; set; }

        // Limit = max(ხელფ.×1%, შემ.×1%)
        public decimal AllowedLimit =>
            Math.Max(AnnualSalaryFund * 0.01m, AnnualRevenue * 0.01m);

        // Section 20 Sum
        public decimal ExcessAmount =>
            Math.Max(0, ActualRepresentationExpense - AllowedLimit);
    }
}
