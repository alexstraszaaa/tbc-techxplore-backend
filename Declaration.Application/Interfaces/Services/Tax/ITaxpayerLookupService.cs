using Declaration.Application.DTOs.Company;
using Declaration.Application.DTOs.Tax;

namespace Declaration.Application.Interfaces.Services.Tax
{
    public interface ITaxpayerLookupService
    {
        // rs.ge SOAP — auto-fill Company from ID code
        Task<TaxpayerInfo?> LookupByIdentificationCodeAsync(
            string identificationCode, CancellationToken ct = default);
    }
}
