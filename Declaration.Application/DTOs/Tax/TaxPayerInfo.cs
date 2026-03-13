
namespace Declaration.Application.DTOs.Tax
{
    public sealed record TaxpayerInfo(string Name, object NaceCode, string? ActivityType, object Address);
}
