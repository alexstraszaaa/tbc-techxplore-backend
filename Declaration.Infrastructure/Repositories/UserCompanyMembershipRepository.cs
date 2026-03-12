using Declaration.Application.Interfaces.Repositories;
using Declaration.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Infrastructure.Repositories
{
    public class UserCompanyMembershipRepository : IUserCompanyMembershipRepository
    {
        private readonly DeclarationManagementContext _context;

        public UserCompanyMembershipRepository(DeclarationManagementContext context)
        {
            _context = context;
        }
        public Task<bool> HasActiveMembershipAsync(Guid userId, int companyId, CancellationToken ct = default)
        {
            return _context.UserCompanyMemberships.AsNoTracking().AnyAsync(x => x.UserId == userId && x.CompanyId == companyId && x.IsActive, ct);
        }
    }
}
