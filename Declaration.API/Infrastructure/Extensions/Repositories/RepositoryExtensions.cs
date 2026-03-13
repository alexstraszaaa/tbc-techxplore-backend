using Declaration.Application.Interfaces.External;
using Declaration.Application.Interfaces.Repositories;
using Declaration.Infrastructure.Integrations.Mocks.RsGe;
using Declaration.Infrastructure.Repositories;
using Declaration.Infrastructure.Repositories.Errors;

namespace Declaration.API.Infrastructure.Extensions.Repositories
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserCompanyMembershipRepository, UserCompanyMembershipRepository>();
            services.AddScoped<ITaxDeclarationRepository, TaxDeclarationRepository>();
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<ICompanyAccessRepository, CompanyAccessRepository>();
            services.AddScoped<IErrorLogRepository, ErrorLogRepository>();
            services.AddScoped<IRsGeWaybillClient, MockRsGeWaybillClient>();

            return services;
        }
    }
}
