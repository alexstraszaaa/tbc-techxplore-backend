
using Declaration.Application.DTOs.Declarations;
using Declaration.Application.Interfaces.External;

namespace Declaration.Infrastructure.Integrations.Mocks
{
    public sealed class MockTbcPrefillClient : ITbcPrefillClient
    {
        public Task<decimal?> GetAnnualRevenueAsync(int companyId, int year, CancellationToken ct = default)
            => Task.FromResult<decimal?>(1_100_000m);

        public Task<decimal?> GetAnnualSalaryFundAsync(int companyId, int year, CancellationToken ct = default)
            => Task.FromResult<decimal?>(300_000m);

        public Task<decimal?> GetAnnualRepresentationExpenseAsync(int companyId, int year, CancellationToken ct = default)
            => Task.FromResult<decimal?>(4_500m);

        public Task<UpdateProfitDistributionRequest?> GetProfitDistributionAsync(int companyId, int month, int year, CancellationToken ct = default)
            => Task.FromResult<UpdateProfitDistributionRequest?>(new(
                0m, 0m, 0m, 10000m, 0m,
                0m, 0m, 0m, 0m, 0m));

        public Task<UpdatePaymentsToExemptPartiesRequest?> GetPaymentsToExemptPartiesAsync(int companyId, int month, int year, CancellationToken ct = default)
            => Task.FromResult<UpdatePaymentsToExemptPartiesRequest?>(new(
                0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m));

        public Task<UpdateLoanAndCapitalLedgerRequest?> GetLoanAndCapitalLedgerAsync(int companyId, int month, int year, CancellationToken ct = default)
        {
            var loan = new LoanLedgerEntryRequest(0m, 0m, 0m, 0m, 0m);
            var capital = new CapitalLedgerEntryRequest(0m, 0m, 0m);
            return Task.FromResult<UpdateLoanAndCapitalLedgerRequest?>(new(loan, loan, capital, capital));
        }
    }
}
