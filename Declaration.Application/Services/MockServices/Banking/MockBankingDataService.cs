using Declaration.Application.DTOs.Declarations;
using Declaration.Application.Interfaces.Banking;

namespace Declaration.Application.Services.MockServices.Banking
{
    public sealed class MockBankingDataService : IBankingDataService
    {
        public Task<UpdateProfitDistributionRequest?> ExtractProfitDistributionAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            UpdateProfitDistributionRequest data = new(
                DividendFromPreReformEarnings: 0m,
                DividendAfterSpecialStatusLoss: 0m,
                DividendFromInternationalCompanyStatus: 0m,
                DividendFromInvestmentCompanyToNonResident: 10000m,
                PermanentEstablishmentProfitWithdrawal: 0m,
                TP_RelatedParty_MarketPriceExceedsRevenue: 0m,
                TP_RelatedParty_ExpenseExceedsMarketPrice: 0m,
                TP_ExemptParty_MarketPriceExceedsRevenue: 0m,
                TP_ExemptParty_ExpenseExceedsMarketPrice: 0m,
                TP_ControlledTransactionCorrection: 0m
            );

            return Task.FromResult<UpdateProfitDistributionRequest?>(data);
        }

        public Task<UpdatePaymentsToExemptPartiesRequest?> ExtractPaymentsToExemptPartiesAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            UpdatePaymentsToExemptPartiesRequest data = new(
                DebtSecurityPurchaseFromExemptParty: 0m,
                PenaltyPaidToExemptParty: 0m,
                AdvancePaidToExemptParty: 0m,
                LoanOrClaimAcquisitionFromExemptParty: 0m,
                ClaimTransferLossToExemptParty: 0m,
                CapitalContributionOrSharePurchaseInNonResident: 0m,
                LoanToIndividualOrNonResidentPartner: 0m,
                BankLoanToQualifyingPartner: 0m
            );

            return Task.FromResult<UpdatePaymentsToExemptPartiesRequest?>(data);
        }

        public Task<UpdateLoanAndCapitalLedgerRequest?> ExtractLoanAndCapitalLedgerAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            var zeroLoan = new LoanLedgerEntryRequest(0m, 0m, 0m, 0m, 0m);
            var zeroCapital = new CapitalLedgerEntryRequest(0m, 0m, 0m);

            UpdateLoanAndCapitalLedgerRequest data = new(
                LoansGranted: zeroLoan,
                LoansReceived: zeroLoan,
                CompanyCapital: zeroCapital,
                CapitalInOtherCompany: zeroCapital
            );

            return Task.FromResult<UpdateLoanAndCapitalLedgerRequest?>(data);
        }
    }
}
