using Declaration.API.Infrastructure.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

namespace Declaration.API.Infrastructure.Extensions.Swagger
{
    public static class SwaggerServiceExtensions
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services, IConfiguration configuration)
        {
            var documentName = configuration["Swagger:DocumentName"] ?? "v1";
            var title = configuration["Swagger:Title"] ?? "Declaration API";
            var description = configuration["Swagger:Description"] ?? "API for company declaration workflows";

            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(documentName, new OpenApiInfo
                {
                    Title = title,
                    Version = documentName,
                    Description = description
                });

                // Better client-generation stability for frontend codegen
                options.CustomSchemaIds(t => t.FullName?.Replace("+", "."));
                options.CustomOperationIds(api =>
                {
                    var controller = api.ActionDescriptor.RouteValues["controller"];
                    var action = api.ActionDescriptor.RouteValues["action"];
                    return $"{controller}_{action}";
                });

                options.SupportNonNullableReferenceTypes();
                options.SchemaFilter<DateTimeSchemaFilter>();
                options.OperationFilter<AuthorizeOperationFilter>();

                // Load all XML docs that exist (API + referenced projects)
                foreach (var xml in Directory.GetFiles(AppContext.BaseDirectory, "*.xml"))
                {
                    options.IncludeXmlComments(xml, includeControllerXmlComments: true);
                }

                options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Paste JWT token only. Swagger will send: Bearer {token}",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });
            });

            return services;
        }
    }
}
