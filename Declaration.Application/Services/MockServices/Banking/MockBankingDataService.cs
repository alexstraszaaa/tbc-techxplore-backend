using Declaration.Application.DTOs.Declarations;
using Declaration.Application.Interfaces.Banking;

namespace Declaration.Application.Services.MockServices.Banking
{
    public class MockBankingDataService : IBankingDataService
    {
        public Task<UpdateProfitDistributionRequest?> ExtractProfitDistributionAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            // partner withdrew 15,000 GEL dividend this month
            var result = new UpdateProfitDistributionRequest(
                DeclarationId: 0,
                DividendFromPreReformEarnings: 0,
                DividendAfterSpecialStatusLoss: 0,
                DividendFromInternationalCompanyStatus: 0,
                DividendFromInvestmentCompanyToNonResident: 15000,
                PermanentEstablishmentProfitWithdrawal: 0,
                TP_RelatedParty_MarketPriceExceedsRevenue: null,
                TP_RelatedParty_ExpenseExceedsMarketPrice: null,
                TP_ExemptParty_MarketPriceExceedsRevenue: null,
                TP_ExemptParty_ExpenseExceedsMarketPrice: null,
                TP_ControlledTransactionCorrection: null
            );
            return Task.FromResult<UpdateProfitDistributionRequest?>(result);
        }

        public Task<UpdatePaymentsToExemptPartiesRequest?> ExtractPaymentsToExemptPartiesAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            // advance paid to a Cyprus vendor + small loan to individual partner
            var result = new UpdatePaymentsToExemptPartiesRequest(
                DeclarationId: 0,
                DebtSecurityPurchaseFromExemptParty: 0,
                PenaltyPaidToExemptParty: 0,
                AdvancePaidToExemptParty: 5000,
                LoanOrClaimAcquisitionFromExemptParty: 0,
                ClaimTransferLossToExemptParty: 0,
                CapitalContributionOrSharePurchaseInNonResident: 0,
                LoanToIndividualOrNonResidentPartner: 3000,
                BankLoanToQualifyingPartner: null
            );
            return Task.FromResult<UpdatePaymentsToExemptPartiesRequest?>(result);
        }

        public Task<UpdateLoanAndCapitalLedgerRequest?> ExtractLoanAndCapitalLedgerAsync(
            int companyId, int month, int year, CancellationToken ct = default)
        {
            // Existing bank loan being repaid monthly
            var result = new UpdateLoanAndCapitalLedgerRequest(
                DeclarationId: 0,
                LoansGranted: new LoanLedgerEntryRequest(
                    OpeningBalance: 3000,
                    Increase: 0,
                    IncreaseFromRevaluation: 0,
                    Decrease: 3000,  // loan fully returned this month
                    DecreaseFromRevaluation: 0),
                LoansReceived: new LoanLedgerEntryRequest(
                    OpeningBalance: 50000,
                    Increase: 0,
                    IncreaseFromRevaluation: 0,
                    Decrease: 2500,  // monthly repayment
                    DecreaseFromRevaluation: 0),
                CompanyCapital: new CapitalLedgerEntryRequest(
                    OpeningBalance: 100000,
                    Increase: 0,
                    Decrease: 0),
                CapitalInOtherCompany: new CapitalLedgerEntryRequest(
                    OpeningBalance: 0,
                    Increase: 0,
                    Decrease: 0)
            );
            return Task.FromResult<UpdateLoanAndCapitalLedgerRequest?>(result);
        }
    }
}
