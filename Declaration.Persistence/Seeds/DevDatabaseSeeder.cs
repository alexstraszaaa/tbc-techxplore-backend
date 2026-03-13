using Declaration.Domain.Entity;
using Declaration.Domain.Entity.Security;
using Declaration.Domain.Enums;
using Declaration.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Declaration.Persistence.Seeds
{
    public static class DevDatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
        {
            using var scope = services.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<DeclarationManagementContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            await db.Database.MigrateAsync(ct);

            await EnsureRoleAsync(roleManager, "Owner");
            await EnsureRoleAsync(roleManager, "Accountant");
            await EnsureRoleAsync(roleManager, "Viewer");
            await EnsureRoleAsync(roleManager, "Developer");

            var owner = await EnsureUserAsync(
                userManager,
                email: "owner@mail.com",
                password: "Owner123!",
                fullName: "Seed Owner");

            await EnsureInRoleAsync(userManager, owner, "Owner");
            await EnsureInRoleAsync(userManager, owner, "Developer");

            var company = await EnsureCompanyAsync(db);

            await EnsureMembershipAsync(db, owner.Id, company.Id, CompanyRole.Owner, ct);
        }

        private static async Task EnsureRoleAsync(RoleManager<IdentityRole<Guid>> roleManager, string roleName)
        {
            if (await roleManager.RoleExistsAsync(roleName)) return;

            var result = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
            if (!result.Succeeded)
                throw new InvalidOperationException($"Failed to create role '{roleName}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        private static async Task<AppUser> EnsureUserAsync(
            UserManager<AppUser> userManager,
            string email,
            string password,
            string fullName)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is not null) return user;

            user = new AppUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                IsActive = true
            };

            var create = await userManager.CreateAsync(user, password);
            if (!create.Succeeded)
                throw new InvalidOperationException($"Failed to create seed user: {string.Join(", ", create.Errors.Select(e => e.Description))}");

            return user;
        }

        private static async Task EnsureInRoleAsync(UserManager<AppUser> userManager, AppUser user, string roleName)
        {
            if (await userManager.IsInRoleAsync(user, roleName)) return;

            var result = await userManager.AddToRoleAsync(user, roleName);
            if (!result.Succeeded)
                throw new InvalidOperationException($"Failed to assign role '{roleName}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        private static async Task<Company> EnsureCompanyAsync(DeclarationManagementContext db)
        {
            const string tin = "123456789";

            var company = await db.Companies.FirstOrDefaultAsync(x => x.TaxIdentificationNumber == tin);
            if (company is not null) return company;

            company = new Company
            {
                Name = "Test Company LLC",
                TaxIdentificationNumber = tin,
                Status = CompanyStatus.Resident,
                Address = "Tbilisi",
                ActivityType = "IT Services",
                NaceCode = "6201"
            };

            db.Companies.Add(company);
            await db.SaveChangesAsync();

            return company;
        }

        private static async Task EnsureMembershipAsync(
            DeclarationManagementContext db,
            Guid userId,
            int companyId,
            CompanyRole role,
            CancellationToken ct)
        {
            var exists = await db.UserCompanyMemberships
                .AnyAsync(x => x.UserId == userId && x.CompanyId == companyId, ct);

            if (exists) return;

            db.UserCompanyMemberships.Add(new UserCompanyMembership
            {
                UserId = userId,
                CompanyId = companyId,
                Role = role,
                IsActive = true
            });

            await db.SaveChangesAsync(ct);
        }
    }
}
