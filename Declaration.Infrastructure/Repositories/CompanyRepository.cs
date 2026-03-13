using Declaration.Application.Interfaces.Repositories;
using Declaration.Domain.Entity;
using Declaration.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Infrastructure.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly DeclarationManagementContext _context;

        public CompanyRepository(DeclarationManagementContext context)
            => _context = context;

        public async Task<Company?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _context.Companies.FindAsync([id], ct);

        public async Task<Company?> GetByIdentificationCodeAsync(string code, CancellationToken ct = default)
            => await _context.Companies
                .FirstOrDefaultAsync(c => c.TaxIdentificationNumber == code, ct);

        public async Task<bool> ExistsAsync(int id, CancellationToken ct = default)
            => await _context.Companies.AnyAsync(c => c.Id == id, ct);

        public async Task<IEnumerable<Company>> GetAllAsync(CancellationToken ct = default)
            => await _context.Companies.AsNoTracking().ToListAsync(ct);

        public async Task<bool> ExistsByTinAsync(string tin, CancellationToken ct = default)
            => await _context.Companies.AsNoTracking().AnyAsync(c => c.TaxIdentificationNumber == tin, ct);

        public async Task AddAsync(Company company, CancellationToken ct = default)
        {
            await _context.Companies.AddAsync(company, ct);
            await _context.SaveChangesAsync(ct);
        }
    }
}
