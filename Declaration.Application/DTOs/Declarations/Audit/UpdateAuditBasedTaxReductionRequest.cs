namespace Declaration.Application.DTOs.Declarations.Audit
{
    public record UpdateAuditBasedTaxReductionRequest(
        int DeclarationId,
        string TaxDemandNumber,
        DateTime TaxDemandDate,
        decimal AuditedTaxableAmount
    );
}
