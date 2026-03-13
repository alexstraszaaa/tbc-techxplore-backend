using Declaration.Application.Interfaces.Access;
using Declaration.Application.Interfaces.Repositories;
using Declaration.Application.Interfaces.Services.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Application.Services.Access
{
    public sealed class CompanyAccessService : ICompanyAccessService
    {
        private readonly IUserCompanyMembershipRepository _repo;

        public CompanyAccessService(IUserCompanyMembershipRepository repo)
        {
            _repo = repo;
        }

        public Task<bool> CanAccessCompanyAsync(Guid userId, int companyId, CancellationToken ct)
        {
            return _repo.HasActiveMembershipAsync(userId, companyId, ct);
        }
    }
}
