
using Declaration.Application.Interfaces.External;

namespace Declaration.Infrastructure.Integrations.Mocks
{
    public sealed class MockRsPrefillClient : IRsPrefillClient
    {
        public Task<decimal?> GetAnnualRevenueByTinAsync(string tin, int year, CancellationToken ct = default)
            => Task.FromResult<decimal?>(1_250_000m);

        public Task<decimal?> GetAnnualSalaryFundByTinAsync(string tin, int year, CancellationToken ct = default)
            => Task.FromResult<decimal?>(320_000m);
    }
}
