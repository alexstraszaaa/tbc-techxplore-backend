using Declaration.Application.Interfaces.Repositories;
using Declaration.Domain.Entity;
using Declaration.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Infrastructure.Repositories
{
    public class TaxDeclarationRepository : ITaxDeclarationRepository
    {
        private readonly DeclarationManagementContext _context;

        public TaxDeclarationRepository(DeclarationManagementContext context)
        {
            _context = context;
        }
        public async Task AddAsync(TaxDeclaration declaration, CancellationToken ct = default)
        {
            await _context.TaxDeclarations.AddAsync(declaration, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var declaration = await _context.TaxDeclarations.FindAsync([id], ct);
            if (declaration is null) return;
            _context.TaxDeclarations.Remove(declaration);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> ExistsAsync(
        int companyId, int month, int year, CancellationToken ct = default) =>
        await _context.TaxDeclarations
            .AnyAsync(d =>
                d.CompanyId == companyId &&
                d.Month == month &&
                d.Year == year, ct);

        public async Task<IReadOnlyList<TaxDeclaration>> GetByCompanyAsync(
        int companyId, int page, int pageSize, CancellationToken ct = default) =>
        await _context.TaxDeclarations
            .Include(d => d.Company)
            .Include(d => d.TaxComputation)
            .Where(d => d.CompanyId == companyId)
            .OrderByDescending(d => d.Year)
            .ThenByDescending(d => d.Month)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        public async Task<TaxDeclaration?> GetByIdAsync(
        int id, CancellationToken ct = default) =>
        await _context.TaxDeclarations
            .Include(d => d.Company)
            .Include(d => d.TaxComputation)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        public async Task<TaxDeclaration?> GetByIdWithAllSectionsAsync(
        int id, CancellationToken ct = default) =>
        await _context.TaxDeclarations
            .Include(d => d.Company)
            .Include(d => d.ProfitDistribution)
            .Include(d => d.NonBusinessExpenses)
            .Include(d => d.PaymentsToExemptParties)
            .Include(d => d.FreeSupplyAndShortages)
            .Include(d => d.ExcessRepresentationExpense)
            .Include(d => d.LoanAndCapitalLedger)
                .ThenInclude(l => l.LoansGranted)
            .Include(d => d.LoanAndCapitalLedger)
                .ThenInclude(l => l.LoansReceived)
            .Include(d => d.LoanAndCapitalLedger)
                .ThenInclude(l => l.CompanyCapital)
            .Include(d => d.LoanAndCapitalLedger)
                .ThenInclude(l => l.CapitalInOtherCompany)
            .Include(d => d.TaxComputation)
            .Include(d => d.OldSystemTaxCredit)
            .Include(d => d.OldSystemTaxCreditCorrections)
            .Include(d => d.AuditBasedTaxReduction)
            .Include(d => d.GamblingTaxComputation)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        public async Task<TaxDeclaration?> GetByPeriodAsync(
        int companyId, int month, int year, CancellationToken ct = default) =>
        await _context.TaxDeclarations
            .Include(d => d.TaxComputation)
            .FirstOrDefaultAsync(d =>
                d.CompanyId == companyId &&
                d.Month == month &&
                d.Year == year, ct);

        public async Task UpdateAsync(TaxDeclaration declaration, CancellationToken ct = default)
        {
            _context.TaxDeclarations.Update(declaration);
            await _context.SaveChangesAsync(ct);
        }
    }
}
