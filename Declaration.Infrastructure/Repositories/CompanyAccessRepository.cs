using Declaration.Application.Interfaces.Repositories;
using Declaration.Domain.Entity.Security;
using Declaration.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Infrastructure.Repositories
{
    public class CompanyAccessRepository : ICompanyAccessRepository
    {
        private readonly DeclarationManagementContext _context;

        public CompanyAccessRepository(DeclarationManagementContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsActiveAsync(
            Guid userId, int companyId, CancellationToken ct = default)
            => await _context.UserCompanyMemberships
                .AnyAsync(m =>
                    m.UserId == userId &&
                    m.CompanyId == companyId &&
                    m.IsActive, ct);

        public async Task AddAsync(
            UserCompanyMembership membership, CancellationToken ct = default)
        {
            await _context.UserCompanyMemberships.AddAsync(membership, ct);
            await _context.SaveChangesAsync(ct);
        }
    }
}
