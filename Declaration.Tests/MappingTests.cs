
using Declaration.Application.DTOs.Company;
using Declaration.Application.DTOs.Declarations;
using Declaration.Application.DTOs.Declarations.Audit;
using Declaration.Application.DTOs.Declarations.SectionDTOs;
using Declaration.Application.Mapping;
using Declaration.Domain.Entity;
using Declaration.Domain.Entity.Attachments.Appendix1.Part5;
using Declaration.Domain.Entity.Attachments.Appendix3;
using Mapster;

namespace Declaration.Tests
{
    public class MappingTests
    {
        public MappingTests()
        {
            MappingConfig.Configure();
        }

        [Fact]
        public void Company_Should_Map_To_Response()
        {
            var company = new Company
            {
                Name = "ACME",
                TaxIdentificationNumber = "123"
            };

            var dto = company.Adapt<CompanyResponse>();

            Assert.Equal(company.Name, dto.Name);
            Assert.Equal(company.TaxIdentificationNumber, dto.TaxIdentificationNumber);
        }

        [Fact]
        public void TaxDeclaration_Should_Map_To_Summary()
        {
            var declaration = new TaxDeclaration
            {
                Company = new Company { Name = "ACME" },
                TaxComputation = new TaxComputation
                {
                    TaxDue = 100,
                    TaxRefund = 10
                }
            };

            var dto = declaration.Adapt<DeclarationSummaryResponse>();

            Assert.Equal("ACME", dto.CompanyName);
            Assert.Equal(100, dto.TaxDue);
            Assert.Equal(10, dto.TaxRefund);
        }

        [Fact]
        public void ProfitDistribution_Should_Map_To_Response()
        {
            var entity = new ProfitDistribution
            {
                Id = 1,
                TaxDeclarationId = 1,
                TransferPricing_RelatedParty_MarketPriceExceedsRevenue = 5,
                DividendFromPreReformEarnings = 0,
                DividendAfterSpecialStatusLoss = 0,
                DividendFromInternationalCompanyStatus = 0,
                DividendFromInvestmentCompanyToNonResident = 0,
                PermanentEstablishmentProfitWithdrawal = 0,
                TransferPricing_RelatedParty_ExpenseExceedsMarketPrice = 0,
                TransferPricing_ExemptParty_MarketPriceExceedsRevenue = 0,
                TransferPricing_ExemptParty_ExpenseExceedsMarketPrice = 0,
                TransferPricing_ControlledTransactionCorrection = 0
            };

            var dto = entity.Adapt<Application.DTOs.Declarations.SectionDTOs.ProfitDistributionResponse>();

            Assert.Equal(5, dto.TP_RelatedParty_MarketPriceExceedsRevenue);
        }

        [Fact]
        public void UpdateProfitDistributionRequest_Should_Map_To_Entity()
        {
            var request = new UpdateProfitDistributionRequest(
                DividendFromPreReformEarnings: 10,
                DividendAfterSpecialStatusLoss: 0,
                DividendFromInternationalCompanyStatus: 0,
                DividendFromInvestmentCompanyToNonResident: 0,
                PermanentEstablishmentProfitWithdrawal: 0,
            
                TP_RelatedParty_MarketPriceExceedsRevenue: 5,
                TP_RelatedParty_ExpenseExceedsMarketPrice: null,
                TP_ExemptParty_MarketPriceExceedsRevenue: null,
                TP_ExemptParty_ExpenseExceedsMarketPrice: null,
                TP_ControlledTransactionCorrection: null
            );

            var entity = request.Adapt<ProfitDistribution>();

            Assert.Equal(
                request.TP_RelatedParty_MarketPriceExceedsRevenue,
                entity.TransferPricing_RelatedParty_MarketPriceExceedsRevenue);
        }

        [Fact]
        public void TaxComputation_Should_Calculate_TotalCredits()
        {
            var entity = new TaxComputation
            {
                CreditFromOldSystem = 10,
                CreditFromForeignTax = 20,
                CreditFromArticle309 = 30
            };

            var dto = entity.Adapt<Application.DTOs.Declarations.SectionDTOs.TaxComputationResponse>();

            Assert.Equal(60, dto.TotalCredits);
        }

        [Fact]
        public void TaxDeclaration_Should_Map_To_Detail()
        {
            var declaration = new TaxDeclaration
            {
                Company = new Company { Name = "ACME" }
            };

            var dto = declaration.Adapt<DeclarationDetailResponse>();

            Assert.Equal("ACME", dto.CompanyName);
        }

        [Fact]
        public void FreeSupply_Should_Map_To_Response()
        {
            var entity = new FreeSupplyAndShortages
            {
                InventoryAndFixedAssetShortage = 10,
                OtherFreeSupplyOrCashTransfer = 20
            };

            var dto = entity.Adapt<FreeSupplyAndShortagesResponse>();

            Assert.Equal(10, dto.InventoryShortage);
            Assert.Equal(20, dto.OtherFreeSupply);
        }

        [Fact]
        public void LoanLedgerEntryRequest_Should_Map_To_Entity()
        {
            var request = new LoanLedgerEntryRequest(
                OpeningBalance: 100,
                Increase: 50,
                IncreaseFromRevaluation: 0,
                Decrease: 20,
                DecreaseFromRevaluation: 0
            );

            var entity = request.Adapt<LoanLedgerEntry>();

            Assert.Equal(100, entity.OpeningBalance);
            Assert.Equal(50, entity.Increase);
            Assert.Equal(20, entity.Decrease);
        }

        [Fact]
        public void CapitalLedgerEntryRequest_Should_Map_To_Entity()
        {
            var request = new CapitalLedgerEntryRequest(
                OpeningBalance: 200,
                Increase: 100,
                Decrease: 50
            );

            var entity = request.Adapt<CapitalLedgerEntry>();

            Assert.Equal(200, entity.OpeningBalance);
            Assert.Equal(100, entity.Increase);
            Assert.Equal(50, entity.Decrease);
        }

        [Fact]
        public void TaxDeclaration_Should_Handle_Null_Company()
        {
            var declaration = new TaxDeclaration
            {
                Company = null
            };

            var dto = declaration.Adapt<DeclarationSummaryResponse>();

            Assert.Equal(string.Empty, dto.CompanyName);
        }

        [Fact]
        public void Mapster_Config_Should_Be_Valid()
        {
            MappingConfig.Configure();
            TypeAdapterConfig.GlobalSettings.Compile();
        }

        [Fact]
        public void OldSystemTaxCredit_Should_Map_Renamed_Fields()
        {
            var entity = new OldSystemTaxCredit
            {
                TaxPaidInOldSystem = 100,
                NetProfitInOldSystem = 200,
                SharesTransferredInLieuOfDividend = 50
            };

            var dto = entity.Adapt<OldSystemTaxCreditResponse>();

            Assert.Equal(100, dto.PaidTax_2008_2017);
            Assert.Equal(200, dto.NetProfit_2008_2017);
            Assert.Equal(50, dto.TransferredShares);
        }

        [Fact]
        public void AuditBasedTaxReduction_Should_Map_DeclarationId()
        {
            var entity = new AuditBasedTaxReduction
            {
                TaxDeclarationId = 42,
                TaxDemandNumber = "ABC",
                TaxDemandDate = DateTime.UtcNow,
                AuditedTaxableAmount = 500
            };

            var dto = entity.Adapt<AuditBasedTaxReductionResponse>();

            Assert.Equal(42, dto.DeclarationId);
        }

        [Fact]
        public void LoanLedgerEntry_Should_Map_To_Response()
        {
            var entity = new LoanLedgerEntry
            {
                OpeningBalance = 100,
                Increase = 50,
                IncreaseFromRevaluation = 5,
                Decrease = 20,
                DecreaseFromRevaluation = 2
                // Don't set ClosingBalance - it's calculated automatically
            };

            var dto = entity.Adapt<LoanLedgerEntryResponse>();

            Assert.Equal(100, dto.OpeningBalance);
            // ClosingBalance = OpeningBalance + Increase - Decrease = 100 + 50 - 20 = 130
            Assert.Equal(130, dto.ClosingBalance);
        }

        [Fact]
        public void LoanAndCapitalLedger_Should_Map_Nested_Entries()
        {
            var entity = new LoanAndCapitalLedger
            {
                LoansGranted = new LoanLedgerEntry { OpeningBalance = 10 },
                LoansReceived = new LoanLedgerEntry { OpeningBalance = 20 },
                CompanyCapital = new CapitalLedgerEntry { OpeningBalance = 30 },
                CapitalInOtherCompany = new CapitalLedgerEntry { OpeningBalance = 40 }
            };

            var dto = entity.Adapt<LoanAndCapitalLedgerResponse>();

            Assert.Equal(10, dto.LoansGranted.OpeningBalance);
            Assert.Equal(20, dto.LoansReceived.OpeningBalance);
            Assert.Equal(30, dto.CompanyCapital.OpeningBalance);
            Assert.Equal(40, dto.CapitalInOtherCompany.OpeningBalance);
        }
    }
}
