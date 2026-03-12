using Declaration.Persistence;
using Declaration.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Declaration.API.Infrastructure.Extensions
{
    public static class DatabaseServiceExtensions
    {
        public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            services.AddDbContext<DeclarationManagementContext>(options => options.UseSqlServer(
                configuration.GetConnectionString(nameof(ConnectionString.DefaultConnection))
                ));

            return services;
        }
    }
}
