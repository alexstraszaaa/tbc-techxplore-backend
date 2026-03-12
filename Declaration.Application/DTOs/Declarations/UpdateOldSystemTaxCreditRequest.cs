namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateOldSystemTaxCreditRequest(
        int DeclarationId,
        decimal TaxPaidInOldSystem,
        decimal NetProfitInOldSystem,
        decimal SharesTransferredInLieuOfDividend
    );
}
