using Declaration.API.Infrastructure.Extensions;
using Declaration.API.Infrastructure.Extensions.Middlewares;
using Declaration.API.Infrastructure.Extensions.Repositories;
using Declaration.API.Infrastructure.Extensions.Security;
using Declaration.API.Infrastructure.Extensions.Service;
using Declaration.API.Infrastructure.Extensions.Swagger;
using Declaration.API.Infrastructure.Validators;
using Declaration.Application.Mapping;
using Declaration.Persistence;
using Declaration.Persistence.Seeds;
using Hangfire;
using Mapster;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
MappingConfig.Configure();
builder.Services.AddMapster();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services
    .AddDatabase(builder.Configuration)
    .AddIdentityAndJwt(builder.Configuration)
    .AddCompanyAuthorization()
    .AddRepositories()
    .AddApplicationServices()
    .AddValidation()
    .AddSwagger(builder.Configuration);

builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString(nameof(ConnectionString.DefaultConnection))));

builder.Services.AddHangfireServer();

var app = builder.Build();

app.UseHangfireDashboard("/hangfire");

// Configure the HTTP request pipeline.
var swaggerEnabled = app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled");
if (swaggerEnabled)
{
    var swaggerDocumentName = app.Configuration["Swagger:DocumentName"] ?? "v1";
    var swaggerRoutePrefix = app.Configuration["Swagger:RoutePrefix"] ?? "docs";
    var swaggerJsonRouteTemplate = app.Configuration["Swagger:JsonRouteTemplate"] ?? "docs/{documentName}/openapi.json";
    var swaggerEndpoint = "/" + swaggerJsonRouteTemplate.Replace("{documentName}", swaggerDocumentName, StringComparison.OrdinalIgnoreCase);
    var swaggerTitle = app.Configuration["Swagger:Title"] ?? "Declaration API";

    app.UseSwagger(c => c.RouteTemplate = swaggerJsonRouteTemplate);
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint(swaggerEndpoint, $"{swaggerTitle} {swaggerDocumentName}");
        c.RoutePrefix = swaggerRoutePrefix;
        c.EnablePersistAuthorization();
        c.DisplayRequestDuration();
        c.DocExpansion(DocExpansion.None);
    });
}

app.UseGlobalExceptionHandling();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// seed data
await DevDatabaseSeeder.SeedAsync(app.Services);

app.Run();
