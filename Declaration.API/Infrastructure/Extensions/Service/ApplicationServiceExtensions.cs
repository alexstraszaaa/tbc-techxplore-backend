using Declaration.Application.Interfaces.Access;
using Declaration.Application.Interfaces.Banking;
using Declaration.Application.Interfaces.External;
using Declaration.Application.Interfaces.Repositories;
using Declaration.Application.Interfaces.Services.Company;
using Declaration.Application.Interfaces.Services.Declaration;
using Declaration.Application.Interfaces.Services.Logging;
using Declaration.Application.Interfaces.Services.Tax;
using Declaration.Application.Services.Access;
using Declaration.Application.Services.Companies;
using Declaration.Application.Services.Declaration;
using Declaration.Application.Services.External;
using Declaration.Application.Services.Logging;
using Declaration.Application.Services.MockServices.Banking;
using Declaration.Infrastructure;
using Declaration.Infrastructure.Integrations.Mocks.RsGe;
using Declaration.Infrastructure.Integrations.Mocks.Tbc;
using Declaration.Infrastructure.Repositories;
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

            services.AddScoped<IDeclarationCalculationService, DeclarationCalculationService>();
            services.AddScoped<ITaxDeclarationService, TaxDeclarationService>();
            services.AddScoped<ICompanyService, CompanyService>();

            services.AddHttpClient<ITaxpayerLookupService, RsGeTaxpayerLookupService>();

            services.AddScoped<IRsPrefillClient, MockRsPrefillClient>();
            services.AddScoped<ITbcPrefillClient, MockTbcPrefillClient>();
            services.AddScoped<IBankingDataService, MockBankingDataService>();

            services.AddScoped<IErrorLogService, ErrorLogService>();
            services.AddScoped<IErrorLogQueryService, ErrorLogQueryService>();

            return services;
        }
    }
}
