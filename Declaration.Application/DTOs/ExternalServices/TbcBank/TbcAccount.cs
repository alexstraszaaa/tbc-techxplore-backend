namespace Declaration.Application.DTOs.ExternalServices.TbcBank
{
    public record TbcAccount(
        string AccountId,
        string Currency,
        string Status,
        string AccountNumber
)   ;
}
