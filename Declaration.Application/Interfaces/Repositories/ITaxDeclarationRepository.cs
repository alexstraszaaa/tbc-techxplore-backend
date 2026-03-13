using Declaration.Domain.Entity;

namespace Declaration.Application.Interfaces.Repositories
{
    public interface ITaxDeclarationRepository
    {
        // Full load — used when calculating or submitting
        Task<TaxDeclaration?> GetByIdWithAllSectionsAsync(int id, CancellationToken ct = default);

        // Lightweight — used for lists
        Task<TaxDeclaration?> GetByIdAsync(int id, CancellationToken ct = default);

        // Check duplicate — one declaration per company per month/year
        Task<bool> ExistsAsync(int companyId, int month, int year, CancellationToken ct = default);

        // List for a company — paginated
        Task<IReadOnlyList<TaxDeclaration>> GetByCompanyAsync(
            int companyId,
            int page,
            int pageSize,
            CancellationToken ct = default);

        // Needed for OldSystemTaxCredit correction lookups
        Task<TaxDeclaration?> GetByPeriodAsync(
            int companyId,
            int month,
            int year,
            CancellationToken ct = default);

        Task AddAsync(TaxDeclaration declaration, CancellationToken ct = default);
        Task UpdateAsync(TaxDeclaration declaration, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
