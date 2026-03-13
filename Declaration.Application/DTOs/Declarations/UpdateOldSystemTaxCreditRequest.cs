namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Update old system tax credit section.</summary>
    public record UpdateOldSystemTaxCreditRequest(
        decimal TaxPaidInOldSystem,
        decimal NetProfitInOldSystem,
        decimal SharesTransferredInLieuOfDividend
    );
}
