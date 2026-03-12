using Declaration.Application.Interfaces.Access;
using Declaration.Application.Interfaces.Services;
using Declaration.Application.Services.Access;
using Declaration.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace Declaration.API.Infrastructure.Extensions.Service
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ICompanyAccessService, CompanyAccessService>();

            services.AddScoped<IAuthorizationHandler, CompanyAccessHandler>();

            return services;
        }
    }
}
