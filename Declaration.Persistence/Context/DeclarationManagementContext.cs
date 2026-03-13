using Declaration.Domain.Entity;
using Declaration.Domain.Entity.Error;
using Declaration.Domain.Entity.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Persistence.Context
{
    public class DeclarationManagementContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
    {
        public DbSet<Company> Companies { get; set; }
        public DbSet<TaxDeclaration> TaxDeclarations { get; set; }

        public DbSet<UserCompanyMembership> UserCompanyMemberships => Set<UserCompanyMembership>();
        public DbSet<CompanyIntegration> CompanyIntegrations => Set<CompanyIntegration>();

        public DbSet<ApiErrorLog> ApiErrorLogs => Set<ApiErrorLog>();

        public DeclarationManagementContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeclarationManagementContext).Assembly);

            // quick config for user
            modelBuilder.Entity<UserCompanyMembership>()
            .HasIndex(x => new { x.UserId, x.CompanyId })
            .IsUnique();

            //modelBuilder.Entity<CompanyIntegration>()
            //    .HasIndex(x => new { x.CompanyId, x.Provider })
            //    .IsUnique();
        }
    }
}
