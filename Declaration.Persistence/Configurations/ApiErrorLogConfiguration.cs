using Declaration.Domain.Entity.Error;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Declaration.Persistence.Configurations
{
    public class ApiErrorLogConfiguration : IEntityTypeConfiguration<ApiErrorLog>
    {
        public void Configure(EntityTypeBuilder<ApiErrorLog> builder)
        {
            builder.ToTable("ApiErrorLogs");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAtUtc).IsRequired();
            builder.Property(x => x.TraceId).HasMaxLength(128).IsRequired();
            builder.Property(x => x.StatusCode).IsRequired();
            builder.Property(x => x.ErrorCode).HasMaxLength(64).IsRequired();
            builder.Property(x => x.ErrorMessage).HasMaxLength(2048).IsRequired();

            builder.Property(x => x.ExceptionType).HasMaxLength(512);
            builder.Property(x => x.ExceptionMessage).HasMaxLength(4000);
            builder.Property(x => x.RequestPath).HasMaxLength(512);
            builder.Property(x => x.HttpMethod).HasMaxLength(16);
            builder.Property(x => x.QueryString).HasMaxLength(2048);
            builder.Property(x => x.UserId).HasMaxLength(128);
            builder.Property(x => x.EnvironmentName).HasMaxLength(64);

            builder.HasIndex(x => x.TraceId);
            builder.HasIndex(x => x.CreatedAtUtc);
            builder.HasIndex(x => x.StatusCode);
        }
    }
}
