using Declaration.Application.DTOs.Company;
using Declaration.Application.DTOs.Declarations;
using Declaration.Application.DTOs.Declarations.Audit;
using Declaration.Application.DTOs.Declarations.SectionDTOs;
using Declaration.Domain.Entity;
using Declaration.Domain.Entity.Attachments.Appendix1;
using Declaration.Domain.Entity.Attachments.Appendix1.Part5;
using Declaration.Domain.Entity.Attachments.Appendix3;
using Mapster;

namespace Declaration.Application.Mapping
{
    public static class MappingConfig
    {
        public static void Configure()
        {
            // ── Company ──────────────────────────────────────────────
            TypeAdapterConfig<Company, CompanyResponse>.NewConfig();

            // ── Ledger entries (must be before Declaration detail) ───
            TypeAdapterConfig<LoanLedgerEntry, LoanLedgerEntryResponse>.NewConfig();
            TypeAdapterConfig<CapitalLedgerEntry, CapitalLedgerEntryResponse>.NewConfig();
            TypeAdapterConfig<LoanAndCapitalLedger, LoanAndCapitalLedgerResponse>.NewConfig();

            // Reverse: request → entity
            TypeAdapterConfig<LoanLedgerEntryRequest, LoanLedgerEntry>.NewConfig();
            TypeAdapterConfig<CapitalLedgerEntryRequest, CapitalLedgerEntry>.NewConfig();

            // ── Section mappings ─────────────────────────────────────
            TypeAdapterConfig<ProfitDistribution, ProfitDistributionResponse>.NewConfig()
                .Map(dest => dest.TP_RelatedParty_MarketPriceExceedsRevenue,
                     src => src.TransferPricing_RelatedParty_MarketPriceExceedsRevenue)
                .Map(dest => dest.TP_RelatedParty_ExpenseExceedsMarketPrice,
                     src => src.TransferPricing_RelatedParty_ExpenseExceedsMarketPrice)
                .Map(dest => dest.TP_ExemptParty_MarketPriceExceedsRevenue,
                     src => src.TransferPricing_ExemptParty_MarketPriceExceedsRevenue)
                .Map(dest => dest.TP_ExemptParty_ExpenseExceedsMarketPrice,
                     src => src.TransferPricing_ExemptParty_ExpenseExceedsMarketPrice)
                .Map(dest => dest.TP_ControlledTransactionCorrection,
                     src => src.TransferPricing_ControlledTransactionCorrection);

            // Reverse: request → entity
            TypeAdapterConfig<UpdateProfitDistributionRequest, ProfitDistribution>.NewConfig()
                .Map(dest => dest.TransferPricing_RelatedParty_MarketPriceExceedsRevenue,
                     src => src.TP_RelatedParty_MarketPriceExceedsRevenue)
                .Map(dest => dest.TransferPricing_RelatedParty_ExpenseExceedsMarketPrice,
                     src => src.TP_RelatedParty_ExpenseExceedsMarketPrice)
                .Map(dest => dest.TransferPricing_ExemptParty_MarketPriceExceedsRevenue,
                     src => src.TP_ExemptParty_MarketPriceExceedsRevenue)
                .Map(dest => dest.TransferPricing_ExemptParty_ExpenseExceedsMarketPrice,
                     src => src.TP_ExemptParty_ExpenseExceedsMarketPrice)
                .Map(dest => dest.TransferPricing_ControlledTransactionCorrection,
                     src => src.TP_ControlledTransactionCorrection);

            TypeAdapterConfig<FreeSupplyAndShortages, FreeSupplyAndShortagesResponse>.NewConfig()
                .Map(dest => dest.InventoryShortage, src => src.InventoryAndFixedAssetShortage)
                .Map(dest => dest.OtherFreeSupply, src => src.OtherFreeSupplyOrCashTransfer);

            TypeAdapterConfig<NonBusinessExpenses, NonBusinessExpensesResponse>.NewConfig();
            TypeAdapterConfig<PaymentsToExemptParties, PaymentsToExemptPartiesResponse>.NewConfig();
            TypeAdapterConfig<ExcessRepresentationExpense, ExcessRepresentationExpenseResponse>.NewConfig();

            TypeAdapterConfig<OldSystemTaxCredit, OldSystemTaxCreditResponse>.NewConfig()
                .Map(dest => dest.PaidTax_2008_2017, src => src.TaxPaidInOldSystem)
                .Map(dest => dest.NetProfit_2008_2017, src => src.NetProfitInOldSystem)
                .Map(dest => dest.TransferredShares, src => src.SharesTransferredInLieuOfDividend);

            TypeAdapterConfig<OldSystemTaxCreditCorrection, OldSystemTaxCreditCorrectionResponse>.NewConfig();

            TypeAdapterConfig<GamblingTaxComputation, GamblingTaxComputationResponse>.NewConfig();

            TypeAdapterConfig<AuditBasedTaxReduction, AuditBasedTaxReductionResponse>.NewConfig()
                .Map(dest => dest.DeclarationId, src => src.TaxDeclarationId)
                .Map(dest => dest.TaxReductionAmount, src => (decimal)0); // comes from TaxComputation — set manually after adapt

            TypeAdapterConfig<TaxComputation, TaxComputationResponse>.NewConfig()
                .Map(dest => dest.TotalCredits,
                     src => src.CreditFromOldSystem + src.CreditFromForeignTax + src.CreditFromArticle309);

            // Declaration
            TypeAdapterConfig<TaxDeclaration, DeclarationSummaryResponse>.NewConfig()
                .Map(dest => dest.CompanyName,
                     src => src.Company != null ? src.Company.Name : string.Empty)
                .Map(dest => dest.TaxDue,
                     src => src.TaxComputation != null ? src.TaxComputation.TaxDue : (decimal?)null)
                .Map(dest => dest.TaxRefund,
                     src => src.TaxComputation != null ? src.TaxComputation.TaxRefund : (decimal?)null);

            TypeAdapterConfig<TaxDeclaration, DeclarationDetailResponse>.NewConfig()
                .Map(dest => dest.CompanyName,
                     src => src.Company != null ? src.Company.Name : string.Empty);

            TypeAdapterConfig.GlobalSettings.Compile();
        }
    }
}
