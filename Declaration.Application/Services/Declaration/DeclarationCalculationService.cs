using Declaration.Application.Interfaces.Services.Declaration;
using Declaration.Domain.Entity;
using Declaration.Domain.Enums;

namespace Declaration.Application.Services.Declaration
{
    public class DeclarationCalculationService : IDeclarationCalculationService
    {
        public TaxComputation Calculate(TaxDeclaration declaration)
        {
            var company = declaration.Company ?? throw new InvalidOperationException("Company must be loaded before calculating.");

            decimal taxRate = company.TaxStatus switch
            {
                CompanyTaxStatus.InternationalCompany => 0.05m,
                CompanyTaxStatus.VirtualZone => 0.05m,
                CompanyTaxStatus.FreeIndustrialZone => 0.00m,
                _ => 0.15m
            };

            // Col.21 — sum all taxable objects
            decimal totalTaxableBase =
            (declaration.ProfitDistribution?.TotalDistributed ?? 0) +
            (declaration.ProfitDistribution?.TransferPricingTotal ?? 0) +
            (declaration.NonBusinessExpenses?.Total ?? 0) +
            (declaration.PaymentsToExemptParties?.Total ?? 0) +
            (declaration.FreeSupplyAndShortages?.Total ?? 0) +
            (declaration.ExcessRepresentationExpense?.ExcessAmount ?? 0) +
            (declaration.GamblingTaxComputation?.TaxableBase ?? 0);

            var computation = declaration.TaxComputation
            ?? new TaxComputation { TaxDeclarationId = declaration.Id };

            computation.TaxRate = taxRate;
            computation.TotalTaxableBase = totalTaxableBase;

            // Col.23 = 21 − 22
            computation.NetTaxableAmount =
                Math.Max(0, totalTaxableBase - computation.ExemptDistributions);

            // Col.24 = 23 × rate / (1 − rate)
            computation.GrossTaxLiability =
                Math.Round(computation.NetTaxableAmount * taxRate / (1 - taxRate), 2);

            // Col.25.1 — from OldSystemTaxCredit (Appendix 1, line 5)
            computation.CreditFromOldSystem =
                declaration.OldSystemTaxCredit?.CreditableAmount ?? 0;

            // Col.25.3 — Article 309 credit (same formula, different source amounts)
            computation.CreditFromArticle309 =
                declaration.OldSystemTaxCredit?.CreditableAmount ?? 0;

            // Col.25 total
            decimal totalCredits =
                computation.CreditFromOldSystem +
                computation.CreditFromForeignTax +
                computation.CreditFromArticle309;

            // Col.26 = 24 − 25 (intentionally not clamped — negative = refund signal)
            computation.TaxAfterCredits =
                Math.Round(computation.GrossTaxLiability - totalCredits, 2);

            // Col.27 = (27.1 + 27.2 + 27.3 + 27.4) / (1 − rate) × rate
            decimal rawReversals =
                computation.RecoveredFromSecurityOrClaimSale +
                computation.RecoveredFromLoanOrAdvanceReturn +
                computation.RecoveredFromDepositGuaranteeRelease +
                computation.RecoveredFromAuditCorrection;

            computation.TotalTaxReduction = taxRate == 0
                ? 0
                : Math.Round(rawReversals / (1 - taxRate) * taxRate, 2);

            // Col.28 and სტ.29
            computation.TaxDue = Math.Max(0, computation.TaxAfterCredits - computation.TotalTaxReduction);
            computation.TaxRefund = Math.Max(0, computation.TotalTaxReduction - computation.TaxAfterCredits);

            return computation;
        }
    }
}
