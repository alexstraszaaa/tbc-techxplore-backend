using Declaration.Domain.Entity;

namespace Declaration.Application.Interfaces.Repositories
{
    public interface ICompanyRepository
    {
        Task<Company?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<Company?> GetByIdentificationCodeAsync(string taxIdentificationNumber, CancellationToken ct = default);
        Task<bool> ExistsAsync(int id, CancellationToken ct = default);
        //Task AddAsync(Company company, CancellationToken ct = default);
        Task<IReadOnlyList<Company>> GetAllAsync(CancellationToken ct = default);
        //Task UpdateAsync(Company company, CancellationToken ct = default);
        Task<bool> ExistsByTinAsync(string tin, CancellationToken ct = default);
        Task AddAsync(Company company, CancellationToken ct = default);
    }
}
