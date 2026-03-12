namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateOldSystemTaxCreditRequest(
    int DeclarationId,
    decimal PaidTax_2008_2017,
    decimal NetProfit_2008_2017,
    decimal TransferredShares
    );
}
