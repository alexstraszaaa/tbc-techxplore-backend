using Declaration.Application.Interfaces.External;

namespace Declaration.Infrastructure.Integrations.Mocks.RsGe
{
    public sealed class MockRsPrefillClient : IRsPrefillClient
    {
        private readonly MockRsGeWaybillClient _waybillClient = new();

        public Task<decimal?> GetAnnualRevenueByTinAsync(string tin, int year, CancellationToken ct = default)
            => Task.FromResult<decimal?>(1_250_000m);

        public Task<decimal?> GetAnnualSalaryFundByTinAsync(string tin, int year, CancellationToken ct = default)
            => Task.FromResult<decimal?>(320_000m);

        // Cancelled waybills = goods left company but not received = shortage
    public async Task<decimal?> GetFreeSupplyAmountAsync(
    string tin, int month, int year, CancellationToken ct = default)
        {
            var waybills = await _waybillClient.GetSellerWaybillsAsync(tin, month, year, ct);
            var amount = waybills.Waybills
                .Where(w => w.Status == -2)  // cancelled after activation
                .Sum(w => w.FullAmount);
            return amount > 0 ? amount : null;
        }

        // Active unclosed waybills = outstanding receivables → LoanAndCapitalLedger
        public async Task<decimal?> GetOutstandingReceivablesAsync(
            string tin, int month, int year, CancellationToken ct = default)
        {
            var waybills = await _waybillClient.GetSellerWaybillsAsync(tin, month, year, ct);
            var amount = waybills.Waybills
                .Where(w => w.Status == 1)  // active, not yet closed
                .Sum(w => w.FullAmount);
            return amount > 0 ? amount : null;
        }
    }
}
