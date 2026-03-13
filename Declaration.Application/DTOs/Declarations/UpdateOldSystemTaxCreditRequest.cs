namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateOldSystemTaxCreditRequest(
        decimal TaxPaidInOldSystem,
        decimal NetProfitInOldSystem,
        decimal SharesTransferredInLieuOfDividend
    );
}
