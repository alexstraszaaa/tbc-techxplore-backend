
namespace Declaration.Application.DTOs.ExternalServices.TbcBank
{
    public record TbcTransaction(
        string TransactionId,
        string Date,
        decimal Amount,
        string Currency,
        string Description,
        string CounterpartyName,
        string Direction,
        bool HasVatInvoice = false,
        bool IsSalary = false,
        bool IsRepresentation = false,
        bool IsAdvanceToIndividual = false,
        bool IsLoanToIndividual = false,
        bool IsDividend = false
    );
}
