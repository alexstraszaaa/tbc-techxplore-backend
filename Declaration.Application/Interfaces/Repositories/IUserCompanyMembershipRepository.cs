namespace Declaration.Application.Interfaces.Repositories
{
    public interface IUserCompanyMembershipRepository
    {
        Task<bool> HasActiveMembershipAsync(Guid userId, int companyId, CancellationToken ct = default);
    }
}
