
namespace Declaration.Application.Interfaces.External
{
    public interface IRsPrefillClient
    {
        Task<decimal?> GetAnnualRevenueByTinAsync(string tin, int year, CancellationToken ct = default);
        Task<decimal?> GetAnnualSalaryFundByTinAsync(string tin, int year, CancellationToken ct = default);
    }
}
