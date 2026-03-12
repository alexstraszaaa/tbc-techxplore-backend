using Declaration.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Persistence.Context
{
    public class DeclarationManagementContext : DbContext
    {
        public DbSet<Company> Companies { get; set; }
        public DbSet<TaxDeclaration> TaxDeclarations { get; set; }

        public DeclarationManagementContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeclarationManagementContext).Assembly);
        }
    }
}
