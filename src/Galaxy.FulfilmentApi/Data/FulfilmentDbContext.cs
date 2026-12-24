using Microsoft.EntityFrameworkCore;

namespace Galaxy.FulfilmentApi.Data;

public sealed class FulfilmentDbContext(DbContextOptions<FulfilmentDbContext> options) : DbContext(options)
{
    public const string Schema = "fulfilment";
    public const string MigrationHistorySchema = Schema;

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers", Schema);
            entity.HasKey(e => e.CustomerId);
            entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
            entity.Property(e => e.NormalizedEmail).HasMaxLength(255)
                .HasComputedColumnSql("upper(ltrim(rtrim([Email])))", stored: true).ValueGeneratedOnAddOrUpdate();
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(30).IsUnicode(false);
            entity.Property(e => e.IsGuest).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
            entity.HasIndex(e => e.NormalizedEmail).IsUnique().HasDatabaseName("UQ_Customers_NormalizedEmail");
        });
    }
}
