namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Old system tax credit section values.</summary>
    public record OldSystemTaxCreditResponse(
    decimal PaidTax_2008_2017,
    decimal NetProfit_2008_2017,
    decimal TransferredShares,
    decimal CreditableAmount // computed = სტ.5
);
}
