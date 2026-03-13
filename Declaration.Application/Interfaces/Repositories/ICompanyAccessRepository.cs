using Declaration.Domain.Entity.Security;

namespace Declaration.Application.Interfaces.Repositories
{
    public interface ICompanyAccessRepository
    {
        Task<bool> ExistsActiveAsync(Guid userId, int companyId, CancellationToken ct = default);
        Task AddAsync(UserCompanyMembership membership, CancellationToken ct = default);
    }
}
