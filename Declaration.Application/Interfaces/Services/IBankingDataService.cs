using Declaration.Application.DTOs.Declarations;

namespace Declaration.Application.Interfaces.Services
{
    public interface IBankingDataService
    {
        // Returns pre-filled section requests based on bank transactions
        Task<UpdateProfitDistributionRequest?> ExtractProfitDistributionAsync(
            int companyId, int month, int year, CancellationToken ct = default);

        Task<UpdatePaymentsToExemptPartiesRequest?> ExtractPaymentsToExemptPartiesAsync(
            int companyId, int month, int year, CancellationToken ct = default);

        Task<UpdateLoanAndCapitalLedgerRequest?> ExtractLoanAndCapitalLedgerAsync(
            int companyId, int month, int year, CancellationToken ct = default);
    }
}
