using Microsoft.EntityFrameworkCore;

namespace Galaxy.CustomerApi.Data;

public sealed class CustomerDbContext(DbContextOptions<CustomerDbContext> options) : DbContext(options)
{
    public const string Schema = "customer";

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

public sealed class Customer
{
    public int CustomerId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string NormalizedEmail { get; private set; } = string.Empty;
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsGuest { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
