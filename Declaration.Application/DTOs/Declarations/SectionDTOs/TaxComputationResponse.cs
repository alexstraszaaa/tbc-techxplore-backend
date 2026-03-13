namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Final tax computation values.</summary>
    public record TaxComputationResponse(
    decimal TotalTaxableBase,           // Col.21
    decimal ExemptDistributions,        // Col.22
    decimal NetTaxableAmount,           // Col.23
    decimal TaxRate,                    // e.g. 0.15
    decimal GrossTaxLiability,          // Col.24
    decimal CreditFromOldSystem,        // Col.25.1
    decimal CreditFromForeignTax,       // Col.25.2
    decimal CreditFromArticle309,       // Col.25.3
    decimal TotalCredits,               // Col.25
    decimal TaxAfterCredits,            // Col.26
    decimal RecoveredFromSecurityOrClaimSale,
    decimal RecoveredFromLoanOrAdvanceReturn,
    decimal RecoveredFromDepositGuaranteeRelease,
    decimal RecoveredFromAuditCorrection,
    decimal TotalTaxReduction,          // Col.27
    decimal TaxDue,                     // Col.28
    decimal TaxRefund                   // Col.29
);
}
