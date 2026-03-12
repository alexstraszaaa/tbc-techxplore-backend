using Declaration.Application.Interfaces.Repositories;
using Declaration.Infrastructure.Repositories;

namespace Declaration.API.Infrastructure.Extensions.Repositories
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserCompanyMembershipRepository, UserCompanyMembershipRepository>();

            return services;
        }
    }
}
