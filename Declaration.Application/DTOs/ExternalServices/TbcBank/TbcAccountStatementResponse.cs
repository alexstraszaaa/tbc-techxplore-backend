namespace Declaration.Application.DTOs.ExternalServices.TbcBank
{
    public record TbcAccountStatementResponse(
        string PeriodFrom,
        string PeriodTo,
        decimal CreditSum,   // total incoming
        decimal DebitSum,    // total outgoing
        decimal OpeningBalance,
        decimal ClosingBalance
    );
}
