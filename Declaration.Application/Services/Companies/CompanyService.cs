using Declaration.Application.DTOs.Company;
using Declaration.Application.Exceptions;
using Declaration.Application.Interfaces.Repositories;
using Declaration.Application.Interfaces.Services.Company;
using Declaration.Application.Interfaces.Services.Tax;
using Declaration.Domain.Entity;
using Declaration.Domain.Entity.Security;
using Declaration.Domain.Enums;
using Mapster;

namespace Declaration.Application.Services.Companies
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repo;
        private readonly ITaxpayerLookupService _taxpayerLookup;
        private readonly ICompanyAccessRepository _membershipRepo;

        public CompanyService(ICompanyRepository repo, ITaxpayerLookupService taxpayerLookup, ICompanyAccessRepository membershipRepo)
        {
            _repo = repo;
            _taxpayerLookup = taxpayerLookup;
            _membershipRepo = membershipRepo;
        }

        public async Task<IEnumerable<CompanyResponse>> GetAll(CancellationToken ct = default)
        {
            var companies = await _repo.GetAllAsync(ct);
            return companies.Adapt<IEnumerable<CompanyResponse>>();
        }

        public async Task<CompanyResponse> CreateFromTinAsync(string tin, Guid userId, CancellationToken ct = default)
        {
            if (await _repo.ExistsByTinAsync(tin, ct))
                throw new ConflictException($"Company with TIN {tin} already exists.");

            var info = await _taxpayerLookup.LookupByIdentificationCodeAsync(tin, ct)
                ?? throw new NotFoundException($"No taxpayer found for TIN {tin}.");

            var company = new Company
            {
                TaxIdentificationNumber = tin,
                Name = info.Name.Trim(),
                Status = CompanyStatus.Resident,
                TaxStatus = CompanyTaxStatus.StandardResident,
                Address = string.Empty,
                ActivityType = string.Empty,
                NaceCode = string.Empty
            };

            await _repo.AddAsync(company, ct);
            await _membershipRepo.AddAsync(new UserCompanyMembership
            {
                UserId = userId,
                CompanyId = company.Id,
                Role = CompanyRole.Owner,
                IsActive = true
            }, ct);
            return company.Adapt<CompanyResponse>();
        }

        public async Task<CompanyResponse?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var company = await _repo.GetByIdAsync(id, ct);
            return company is null ? null : company.Adapt<CompanyResponse>();
        }

        public async Task<CompanyResponse?> GetByTaxIdentificationNumberAsync(
            string tin, CancellationToken ct = default)
        {
            var company = await _repo.GetByIdentificationCodeAsync(tin, ct);
            return company is null ? null : company.Adapt<CompanyResponse>();
        }

        public async Task<IReadOnlyList<CompanyResponse>> GetAllAsync(CancellationToken ct = default)
        {
            var companies = await _repo.GetAllAsync(ct);
            return companies.Adapt<IReadOnlyList<CompanyResponse>>();
        }
    }
}
