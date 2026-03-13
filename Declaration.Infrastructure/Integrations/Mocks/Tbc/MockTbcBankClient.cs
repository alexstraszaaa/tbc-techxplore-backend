using Declaration.Application.DTOs.ExternalServices.TbcBank;

namespace Declaration.Infrastructure.Integrations.Mocks.Tbc
{
    public class MockTbcBankClient
    {
        public TbcAccountsResponse GetAccounts() => new(new List<TbcAccount>
        {
            new("ACC_001", "GEL", "Active", "GE29TB1234567890123456")
        });

        public TbcTransactionsResponse GetTransactions(string accountId, int month, int year) => new(new List<TbcTransaction>
        {
            // Revenue - IN transactions
            new("TX001", $"{year}-{month:D2}-03", 45000m,  "GEL", "მომსახურების საფასური - Invoice #INV-2026-03", "შპს ტექნოლოგი", "IN", HasVatInvoice: true),
            new("TX002", $"{year}-{month:D2}-07", 12000m,  "GEL", "პროდუქციის რეალიზაცია - Invoice #INV-2026-04", "სს გლობალი", "IN", HasVatInvoice: true),

            // Normal business expenses - OUT with VAT invoice
            new("TX003", $"{year}-{month:D2}-05", 8000m,   "GEL", "ოფისის ქირა - Invoice #EXP-2026-01", "შპს უძრავი ქონება", "OUT", HasVatInvoice: true),
            new("TX004", $"{year}-{month:D2}-06", 3500m,   "GEL", "სახელფასო გადარიცხვა - Salary March", "ფიზიკური პირი გიორგი", "OUT", HasVatInvoice: false, IsSalary: true),
            new("TX005", $"{year}-{month:D2}-08", 2800m,   "GEL", "სახელფასო გადარიცხვა - Salary March", "ფიზიკური პირი ნინო", "OUT", HasVatInvoice: false, IsSalary: true),

            // Representation expenses - OUT
            new("TX006", $"{year}-{month:D2}-10", 1200m,   "GEL", "სარეპრეზენტაციო ხარჯი - რესტორანი", "შპს რესტორანი არაგვი", "OUT", HasVatInvoice: true, IsRepresentation: true),
            new("TX007", $"{year}-{month:D2}-14", 900m,    "GEL", "სარეპრეზენტაციო ხარჯი - სასტუმრო", "სს მარიოტი", "OUT", HasVatInvoice: true, IsRepresentation: true),

            // Undocumented expenses - OUT without invoice
            new("TX008", $"{year}-{month:D2}-11", 500m,    "GEL", "სხვა გადახდა", "ფიზიკური პირი დავითი", "OUT", HasVatInvoice: false),
            new("TX009", $"{year}-{month:D2}-15", 300m,    "GEL", "სხვა ხარჯი", "არაიდენტიფიცირებული", "OUT", HasVatInvoice: false),

            // Payments to exempt parties
            new("TX010", $"{year}-{month:D2}-12", 5000m,   "GEL", "ავანსი გაცემული - ფიზიკური პირი", "ფიზიკური პირი ლევანი", "OUT", HasVatInvoice: false, IsAdvanceToIndividual: true),
            new("TX011", $"{year}-{month:D2}-16", 3000m,   "GEL", "სესხი გაცემული - ფიზიკური პირი", "ფიზიკური პირი მარიამი", "OUT", HasVatInvoice: false, IsLoanToIndividual: true),

            // Dividend payments
            new("TX012", $"{year}-{month:D2}-20", 15000m,  "GEL", "დივიდენდის გადახდა - Q1 2026", "ფიზიკური პირი აქციონერი", "OUT", HasVatInvoice: false, IsDividend: true),
        });

        public TbcAccountStatementResponse GetStatement(string accountId, int month, int year) => new(
            PeriodFrom: $"{year}-{month:D2}-01",
            PeriodTo: $"{year}-{month:D2}-28",
            CreditSum: 50000,
            DebitSum: 23000,
            OpeningBalance: 10000,
            ClosingBalance: 37000
        );
    }
}
