using Declaration.API.Middlewares;
using Declaration.Application.Interfaces;
using Declaration.Application.Services;
using Declaration.Application.Services.Access;
using Declaration.Domain.Entity.Security;
using Declaration.Persistence.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Declaration.API.Infrastructure.Extensions.Security
{
    public static class SecurityServiceExtensions
    {
        public static IServiceCollection AddIdentityAndJwt(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services
                .AddIdentityCore<AppUser>(opt =>
                {
                    opt.User.RequireUniqueEmail = true;
                    opt.Password.RequireNonAlphanumeric = false;
                })
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<DeclarationManagementContext>()
                .AddSignInManager();

            services.AddScoped<IJwtTokenService, JwtTokenService>();

            var key = configuration["Jwt:Key"]!;
            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opt =>
                {
                    opt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        ValidateLifetime = true,
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidAudience = configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                    };
                });

            return services;
        }

        public static IServiceCollection AddCompanyAuthorization(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<IAuthorizationHandler, CompanyAccessHandler>();

            services.AddAuthorization(opt =>
            {
                opt.AddPolicy("CompanyAccess", policy =>
                    policy.RequireAuthenticatedUser()
                          .AddRequirements(new CompanyAccessRequirement()));

                opt.AddPolicy("InternalDebug", policy =>
                    policy.RequireAuthenticatedUser()
                        .RequireRole("Developer"));
            });

            services.AddSingleton<IAuthorizationMiddlewareResultHandler, JsonAuthorizationMiddlewareResultHandler>();


            return services;
        }
    }
}
