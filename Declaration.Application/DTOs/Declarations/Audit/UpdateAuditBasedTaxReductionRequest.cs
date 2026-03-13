namespace Declaration.Application.DTOs.Declarations.Audit
{
    /// <summary>Update audit-based tax reduction request.</summary>
    public record UpdateAuditBasedTaxReductionRequest(
        int DeclarationId,
        string TaxDemandNumber,
        DateTime TaxDemandDate,
        decimal AuditedTaxableAmount
    );
}
