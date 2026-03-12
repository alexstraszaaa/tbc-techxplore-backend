using Declaration.Application.DTOs.Company;
using Declaration.Application.Interfaces.Repositories;
using Declaration.Application.Interfaces.Services.Company;
using Declaration.Domain.Entity;

namespace Declaration.Application.Services.Companies
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repo;

        public CompanyService(ICompanyRepository repo)
        {
            _repo = repo;
        }
        public async Task<CompanyResponse?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var company = await _repo.GetByIdAsync(id, ct);
            return company is null ? null : MapToResponse(company);
        }

        public async Task<CompanyResponse?> GetByTaxIdentificationNumberAsync(
            string tin, CancellationToken ct = default)
        {
            var company = await _repo.GetByIdentificationCodeAsync(tin, ct);
            return company is null ? null : MapToResponse(company);
        }

        public async Task<IReadOnlyList<CompanyResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var companies = await _repo.GetAllAsync(ct);
            return companies.Select(MapToResponse).ToList();
        }

        // TODO: fix later, swithc to mapster
        private static CompanyResponse MapToResponse(Company c) => new(
        c.Id,
        c.Name,
        c.TaxIdentificationNumber,
        c.Status,
        c.TaxStatus,
        c.Address,
        c.ActivityType,
        c.NaceCode);
    }
}
