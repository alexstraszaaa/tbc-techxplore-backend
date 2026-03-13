using Declaration.Application.DTOs.Company;

namespace Declaration.Application.Interfaces.Services.Tax
{
    public interface ITaxpayerLookupService
    {
        // rs.ge SOAP — auto-fill Company from ID code
        Task<CompanyResponse?> LookupByIdentificationCodeAsync(
            string identificationCode, CancellationToken ct = default);
    }
}
