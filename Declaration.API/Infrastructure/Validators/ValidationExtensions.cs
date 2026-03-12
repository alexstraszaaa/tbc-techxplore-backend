using Declaration.Application.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace Declaration.API.Infrastructure.Validators
{
    public static class ValidationExtensions
    {
        public static IServiceCollection AddValidation(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
            services.AddFluentValidationAutoValidation();

            return services;
        }
    }
}
