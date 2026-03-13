using Declaration.Application.DTOs.Declarations;
using Declaration.Application.Interfaces.Banking;
using Declaration.Application.Interfaces.External;
using Declaration.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace Declaration.Application.Services.MockServices.Banking
{
    public sealed class MockBankingDataService : IBankingDataService
    {
        private readonly ICompanyRepository _companyRepo;
        private readonly IRsPrefillClient _rs;
        private readonly ITbcPrefillClient _tbc;
        private readonly ILogger<MockBankingDataService> _logger;

        public MockBankingDataService(
            ICompanyRepository companyRepo,
            IRsPrefillClient rs,
            ITbcPrefillClient tbc,
            ILogger<MockBankingDataService> logger)
        {
            _companyRepo = companyRepo;
            _rs = rs;
            _tbc = tbc;
            _logger = logger;
        }

        public async Task<UpdateProfitDistributionRequest?> ExtractProfitDistributionAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            try { return await _tbc.GetProfitDistributionAsync(companyId, month, year, ct); }
            catch (Exception ex) { _logger.LogWarning(ex, "ProfitDistribution prefill failed for company {CompanyId}", companyId); return null; }
        }

        public async Task<UpdatePaymentsToExemptPartiesRequest?> ExtractPaymentsToExemptPartiesAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            try { return await _tbc.GetPaymentsToExemptPartiesAsync(companyId, month, year, ct); }
            catch (Exception ex) { _logger.LogWarning(ex, "Payments prefill failed for company {CompanyId}", companyId); return null; }
        }

        public async Task<UpdateLoanAndCapitalLedgerRequest?> ExtractLoanAndCapitalLedgerAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            try { return await _tbc.GetLoanAndCapitalLedgerAsync(companyId, month, year, ct); }
            catch (Exception ex) { _logger.LogWarning(ex, "Ledger prefill failed for company {CompanyId}", companyId); return null; }
        }

        public async Task<decimal?> ExtractAnnualRevenueAsync(int companyId, int year, CancellationToken ct = default)
        {
            var company = await _companyRepo.GetByIdAsync(companyId, ct);
            if (company is null) return null;

            try
            {
                var rsRevenue = await _rs.GetAnnualRevenueByTinAsync(company.TaxIdentificationNumber, year, ct);
                if (rsRevenue is > 0m) return decimal.Round(rsRevenue.Value, 2);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "RS annual revenue prefill failed for company {CompanyId}", companyId);
            }

            try
            {
                var tbcRevenue = await _tbc.GetAnnualRevenueAsync(companyId, year, ct);
                if (tbcRevenue is > 0m) return decimal.Round(tbcRevenue.Value, 2);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "TBC annual revenue prefill failed for company {CompanyId}", companyId);
            }

            return null;
        }

        public async Task<decimal?> ExtractAnnualSalaryFundAsync(int companyId, int year, CancellationToken ct = default)
        {
            var company = await _companyRepo.GetByIdAsync(companyId, ct);
            if (company is null) return null;

            try
            {
                var rsSalary = await _rs.GetAnnualSalaryFundByTinAsync(company.TaxIdentificationNumber, year, ct);
                if (rsSalary is > 0m) return decimal.Round(rsSalary.Value, 2);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "RS annual salary prefill failed for company {CompanyId}", companyId);
            }

            try
            {
                var tbcSalary = await _tbc.GetAnnualSalaryFundAsync(companyId, year, ct);
                if (tbcSalary is > 0m) return decimal.Round(tbcSalary.Value, 2);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "TBC annual salary prefill failed for company {CompanyId}", companyId);
            }

            return null;
        }

        public async Task<decimal?> ExtractActualRepresentationExpenseAsync(int companyId, int year, CancellationToken ct = default)
        {
            try
            {
                var value = await _tbc.GetAnnualRepresentationExpenseAsync(companyId, year, ct);
                return value is > 0m ? decimal.Round(value.Value, 2) : null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "TBC representation prefill failed for company {CompanyId}", companyId);
                return null;
            }
        }

        public async Task<UpdateNonBusinessExpensesRequest?> ExtractNonBusinessExpensesAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            try 
            { 
                return await _tbc.GetNonBusinessExpensesAsync(companyId, month, year, ct); 
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"NonBusinessExpenses prefill failed for company {companyId}");
                return null;
            }
        }

        public async Task<UpdateFreeSupplyAndShortagesRequest?> ExtractFreeSupplyAndShortagesAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            var company = await _companyRepo.GetByIdAsync(companyId, ct);
            if (company is null) return null;

            try
            {
                var freeSupply = await _rs.GetFreeSupplyAmountAsync(
                    company.TaxIdentificationNumber, month, year, ct);

                return new UpdateFreeSupplyAndShortagesRequest(
                    InventoryAndFixedAssetShortage: 0m,
                    OtherFreeSupplyOrCashTransfer: freeSupply ?? 0m);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "FreeSupply prefill failed for company {CompanyId}", companyId);
                return null;
            }
        }
    }
}
