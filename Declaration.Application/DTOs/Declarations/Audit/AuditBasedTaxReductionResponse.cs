namespace Declaration.Application.DTOs.Declarations.Audit
{
    public record AuditBasedTaxReductionResponse(
        int Id,
        int DeclarationId,
        string TaxDemandNumber,
        DateTime TaxDemandDate,
        decimal AuditedTaxableAmount,
        decimal TaxReductionAmount
    );
}
