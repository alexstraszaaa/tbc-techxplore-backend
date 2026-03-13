
namespace Declaration.Application.DTOs.Tax
{
    /// <summary>Taxpayer lookup information.</summary>
    public sealed record TaxpayerInfo(string Name, object NaceCode, string? ActivityType, object Address);
}
