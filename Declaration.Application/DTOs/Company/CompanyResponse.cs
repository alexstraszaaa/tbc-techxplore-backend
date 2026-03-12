using Declaration.Domain.Enums;

namespace Declaration.Application.DTOs.Company
{
    public record CompanyResponse(
    int Id,
    string Name,
    string IdentificationCode,
    string NaceCode,
    string ActivityType,
    CompanyTaxStatus TaxStatus
    );
}
