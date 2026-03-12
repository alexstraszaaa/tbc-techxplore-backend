namespace Declaration.Application.DTOs.Declarations.ManualInputs
{
    public record UpdateTaxComputationManualInputsRequest(
    int DeclarationId,
    decimal ExemptDistributions,        // Col.22
    decimal CreditFromForeignTax,       // Col.25.2
    decimal RecoveredFromSecurityOrClaimSale,    // Col.27.1
    decimal RecoveredFromLoanOrAdvanceReturn,    // Col.27.2
    decimal RecoveredFromDepositGuaranteeRelease, // Col.27.3
    decimal RecoveredFromAuditCorrection         // Col.27.4
);
}
