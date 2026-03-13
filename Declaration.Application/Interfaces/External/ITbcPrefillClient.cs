using Declaration.Application.DTOs.Declarations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Application.Interfaces.External
{
    public interface ITbcPrefillClient
    {
        Task<decimal?> GetAnnualRevenueAsync(int companyId, int year, CancellationToken ct = default);
        Task<decimal?> GetAnnualSalaryFundAsync(int companyId, int year, CancellationToken ct = default);
        Task<decimal?> GetAnnualRepresentationExpenseAsync(int companyId, int year, CancellationToken ct = default);

        Task<UpdateProfitDistributionRequest?> GetProfitDistributionAsync(int companyId, int month, int year, CancellationToken ct = default);
        Task<UpdatePaymentsToExemptPartiesRequest?> GetPaymentsToExemptPartiesAsync(int companyId, int month, int year, CancellationToken ct = default);
        Task<UpdateLoanAndCapitalLedgerRequest?> GetLoanAndCapitalLedgerAsync(int companyId, int month, int year, CancellationToken ct = default);
        Task<UpdateNonBusinessExpensesRequest?> GetNonBusinessExpensesAsync(int companyId, int month, int year, CancellationToken ct = default);
    }
}
