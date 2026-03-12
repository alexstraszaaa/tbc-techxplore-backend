using Declaration.API.Infrastructure.Extensions;
using Declaration.API.Infrastructure.Extensions.Middlewares;
using Declaration.API.Infrastructure.Extensions.Repositories;
using Declaration.API.Infrastructure.Extensions.Security;
using Declaration.API.Infrastructure.Extensions.Service;
using Declaration.API.Infrastructure.Extensions.Swagger;
using Declaration.API.Infrastructure.Validators;
using Declaration.Persistence.Seeds;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

builder.Services
    .AddDatabase(builder.Configuration)
    .AddIdentityAndJwt(builder.Configuration)
    .AddCompanyAuthorization()
    .AddRepositories()
    .AddApplicationServices()
    .AddValidation()
    .AddSwagger();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(c => c.RouteTemplate = "docs/{documentName}/openapi.json");
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/docs/v1/openapi.json", "Declaration API v1");
        c.RoutePrefix = "docs";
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
