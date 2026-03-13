namespace Declaration.Application.DTOs.Declarations.Audit
{
    /// <summary>Audit-based tax reduction details.</summary>
    public record AuditBasedTaxReductionResponse(
        int Id,
        int DeclarationId,
        string TaxDemandNumber,
        DateTime TaxDemandDate,
        decimal AuditedTaxableAmount,
        decimal TaxReductionAmount
    );
}
