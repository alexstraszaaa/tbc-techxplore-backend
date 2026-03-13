using Declaration.Application.DTOs.Declarations;
namespace Declaration.Application.Interfaces.Banking
{
    public interface IBankingDataService
    {
        Task<UpdateProfitDistributionRequest?> ExtractProfitDistributionAsync(
            int companyId, int month, int year, CancellationToken ct = default);

        Task<UpdatePaymentsToExemptPartiesRequest?> ExtractPaymentsToExemptPartiesAsync(
            int companyId, int month, int year, CancellationToken ct = default);

        Task<UpdateLoanAndCapitalLedgerRequest?> ExtractLoanAndCapitalLedgerAsync(
            int companyId, int month, int year, CancellationToken ct = default);

        Task<decimal?> ExtractAnnualRevenueAsync(int companyId, int year, CancellationToken ct = default);
        Task<decimal?> ExtractAnnualSalaryFundAsync(int companyId, int year, CancellationToken ct = default);
        Task<decimal?> ExtractActualRepresentationExpenseAsync(int companyId, int year, CancellationToken ct = default);
        Task<UpdateNonBusinessExpensesRequest?> ExtractNonBusinessExpensesAsync(int companyId, int month, int year, CancellationToken ct = default);
        Task<UpdateFreeSupplyAndShortagesRequest?> ExtractFreeSupplyAndShortagesAsync(int companyId, int month, int year, CancellationToken ct = default);
    }
}
