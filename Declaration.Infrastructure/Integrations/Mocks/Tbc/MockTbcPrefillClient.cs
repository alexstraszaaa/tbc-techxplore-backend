using Declaration.Application.DTOs.Declarations;
using Declaration.Application.Interfaces.External;

namespace Declaration.Infrastructure.Integrations.Mocks.Tbc
{
    public sealed class MockTbcPrefillClient : ITbcPrefillClient
    {
        private readonly MockTbcBankClient _client = new();

        // Annual revenue = sum of all IN credit transactions
        public Task<decimal?> GetAnnualRevenueAsync(int companyId, int year, CancellationToken ct = default)
        {
            var total = Enumerable.Range(1, 12)
                .SelectMany(m => _client.GetTransactions("ACC_001", m, year).Transactions)
                .Where(t => t.Direction == "IN")
                .Sum(t => t.Amount);
            return Task.FromResult<decimal?>(total);
        }

        // Annual salary = sum of all salary-flagged OUT transactions
        public Task<decimal?> GetAnnualSalaryFundAsync(int companyId, int year, CancellationToken ct = default)
        {
            var total = Enumerable.Range(1, 12)
                .SelectMany(m => _client.GetTransactions("ACC_001", m, year).Transactions)
                .Where(t => t.Direction == "OUT" && t.IsSalary)
                .Sum(t => t.Amount);
            return Task.FromResult<decimal?>(total);
        }

        // Annual representation = sum of representation-flagged OUT transactions
        public Task<decimal?> GetAnnualRepresentationExpenseAsync(int companyId, int year, CancellationToken ct = default)
        {
            var total = Enumerable.Range(1, 12)
                .SelectMany(m => _client.GetTransactions("ACC_001", m, year).Transactions)
                .Where(t => t.Direction == "OUT" && t.IsRepresentation)
                .Sum(t => t.Amount);
            return Task.FromResult<decimal?>(total);
        }

        public Task<UpdateProfitDistributionRequest?> GetProfitDistributionAsync(
        int companyId, int month, int year, CancellationToken ct = default)
        {
            var txs = _client.GetTransactions("ACC_001", month, year).Transactions;
            var dividends = txs.Where(t => t.Direction == "OUT" && t.IsDividend).Sum(t => t.Amount);

            return Task.FromResult<UpdateProfitDistributionRequest?>(new(
                DividendFromPreReformEarnings: 0m,
                DividendAfterSpecialStatusLoss: 0m,
                DividendFromInternationalCompanyStatus: 0m,
                DividendFromInvestmentCompanyToNonResident: dividends,
                PermanentEstablishmentProfitWithdrawal: 0m,
                TP_RelatedParty_MarketPriceExceedsRevenue: 0m,
                TP_RelatedParty_ExpenseExceedsMarketPrice: 0m,
                TP_ExemptParty_MarketPriceExceedsRevenue: 0m,
                TP_ExemptParty_ExpenseExceedsMarketPrice: 0m,
                TP_ControlledTransactionCorrection: 0m));
        }

        public Task<UpdatePaymentsToExemptPartiesRequest?> GetPaymentsToExemptPartiesAsync(
        int companyId, int month, int year, CancellationToken ct = default)
        {
            var txs = _client.GetTransactions("ACC_001", month, year).Transactions
                .Where(t => t.Direction == "OUT").ToList();

            var advances = txs.Where(t => t.IsAdvanceToIndividual).Sum(t => t.Amount);
            var loans = txs.Where(t => t.IsLoanToIndividual).Sum(t => t.Amount);

            return Task.FromResult<UpdatePaymentsToExemptPartiesRequest?>(new(
                DebtSecurityPurchaseFromExemptParty: 0m,
                PenaltyPaidToExemptParty: 0m,
                AdvancePaidToExemptParty: advances,
                LoanOrClaimAcquisitionFromExemptParty: 0m,
                ClaimTransferLossToExemptParty: loans,
                CapitalContributionOrSharePurchaseInNonResident: 0m,
                LoanToIndividualOrNonResidentPartner: 0m,
                BankLoanToQualifyingPartner: 0m));
        }

        public Task<UpdateLoanAndCapitalLedgerRequest?> GetLoanAndCapitalLedgerAsync(
        int companyId, int month, int year, CancellationToken ct = default)
        {
            var stmt = _client.GetStatement("ACC_001", month, year);
            var txs = _client.GetTransactions("ACC_001", month, year).Transactions;

            var loansIssuedInMonth = txs.Where(t => t.Direction == "OUT" && t.IsLoanToIndividual).Sum(t => t.Amount);
            var loansReceivedInMonth = txs.Where(t => t.Direction == "IN").Sum(t => t.Amount);

            var loansGranted = new LoanLedgerEntryRequest(
                OpeningBalance: stmt.OpeningBalance,
                Increase: loansIssuedInMonth,
                IncreaseFromRevaluation: 0m,
                Decrease: 0m,
                DecreaseFromRevaluation: 0m);

            var loansReceived = new LoanLedgerEntryRequest(
                OpeningBalance: stmt.OpeningBalance,
                Increase: loansReceivedInMonth,
                IncreaseFromRevaluation: 0m,
                Decrease: stmt.DebitSum,
                DecreaseFromRevaluation: 0m);

            var capital = new CapitalLedgerEntryRequest(0m, 0m, 0m);

            return Task.FromResult<UpdateLoanAndCapitalLedgerRequest?>(
                new(loansGranted, loansReceived, capital, capital));
        }

        public Task<UpdateNonBusinessExpensesRequest?> GetNonBusinessExpensesAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            var txs = _client.GetTransactions("ACC_001", month, year).Transactions
                .Where(t => t.Direction == "OUT").ToList();

            // Undocumented = OUT without VAT invoice, not salary, not loan, not advance
            var undocumented = txs
                .Where(t => !t.HasVatInvoice && !t.IsSalary && !t.IsLoanToIndividual
                         && !t.IsAdvanceToIndividual && !t.IsDividend)
                .Sum(t => t.Amount);

            return Task.FromResult<UpdateNonBusinessExpensesRequest?>(new(
                UndocumentedExpense: undocumented,
                ExpenseWithoutBusinessPurpose: 0m,
                OtherNonBusinessExpense: 0m));
        }
    }
}
