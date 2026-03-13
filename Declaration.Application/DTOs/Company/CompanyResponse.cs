using Declaration.Domain.Enums;

namespace Declaration.Application.DTOs.Company
{
    /// <summary>Company response payload.</summary>
    public record CompanyResponse(
        int Id,
        string Name,
        string TaxIdentificationNumber,
        CompanyStatus Status,
        CompanyTaxStatus TaxStatus,
        string Address,
        string ActivityType,
        string NaceCode
    );
}
