using Declaration.Application.DTOs.Company;

namespace Declaration.Application.Interfaces.Services.Company
{
    public interface ICompanyService
    {
        //Task<CompanyResponse> CreateAsync(CreateCompanyRequest request, CancellationToken ct = default);
        Task<IEnumerable<CompanyResponse>> GetAll(CancellationToken ct = default);
        Task<CompanyResponse?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<CompanyResponse?> GetByTaxIdentificationNumberAsync(string tin, CancellationToken ct = default);
        Task<IReadOnlyList<CompanyResponse>> GetAllAsync(CancellationToken ct = default);
        Task<CompanyResponse> CreateFromTinAsync(string tin, Guid userId, CancellationToken ct = default);
        //Task<CompanyResponse> UpdateAsync(int id, CreateCompanyRequest request, CancellationToken ct = default);
    }
}
