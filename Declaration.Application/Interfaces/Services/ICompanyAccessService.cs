namespace Declaration.Application.Interfaces.Services
{
    public interface ICompanyAccessService
    {
        Task<bool> CanAccessCompanyAsync(Guid userId, int companyId, CancellationToken ct = default);
    }
}
