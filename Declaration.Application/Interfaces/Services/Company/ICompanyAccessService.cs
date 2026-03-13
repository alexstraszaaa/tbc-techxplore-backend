namespace Declaration.Application.Interfaces.Services.Company
{
    public interface ICompanyAccessService
    {
        Task<bool> CanAccessCompanyAsync(Guid userId, int companyId, CancellationToken ct = default);
    }
}
