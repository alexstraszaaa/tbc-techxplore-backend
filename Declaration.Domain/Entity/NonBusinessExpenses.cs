namespace Declaration.Domain.Entity
{
    // Section 17
    public class NonBusinessExpenses
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        public decimal UndocumentedExpense { get; set; }    // 17.1
        public decimal ExpenseWithoutBusinessPurpose { get; set; }     // 17.2
        public decimal OtherNonBusinessExpense { get; set; }        // 17.3

        // General total
        public decimal Total =>
        UndocumentedExpense + ExpenseWithoutBusinessPurpose + OtherNonBusinessExpense;
    }
}
