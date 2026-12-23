using Microsoft.EntityFrameworkCore;

namespace Galaxy.LocationApi.Data;

public sealed class LocationDbContext(DbContextOptions<LocationDbContext> options) : DbContext(options)
{
    public const string Schema = "location";

    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Cinema> Cinemas => Set<Cinema>();
    public DbSet<Screen> Screens => Set<Screen>();
    public DbSet<SeatMatrixTemplate> SeatMatrixTemplates => Set<SeatMatrixTemplate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable("Locations", Schema);
            entity.HasKey(e => e.LocationId);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Region).HasMaxLength(100);
            entity.Property(e => e.CountryCode).HasColumnType("char(2)").IsUnicode(false).HasDefaultValue("GB");
            entity.Property(e => e.TimeZoneId).HasMaxLength(50).IsUnicode(false).HasDefaultValue("GMT Standard Time");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
            entity.HasIndex(e => new { e.Name, e.CountryCode }).IsUnique().HasDatabaseName("UQ_Locations_Name_Country");
        });
        modelBuilder.Entity<Cinema>(entity =>
        {
            entity.ToTable("Cinemas", Schema);
            entity.HasKey(e => e.CinemaId);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.AddressLine1).HasMaxLength(150);
            entity.Property(e => e.Postcode).HasMaxLength(15).IsUnicode(false);
            entity.Property(e => e.Latitude).HasColumnType("decimal(9,6)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(9,6)");
            entity.Property(e => e.ExternalPlaceId).HasMaxLength(100).IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
            entity.Ignore("Coordinates");
            entity.HasIndex(e => new { e.LocationId, e.Name }).IsUnique().HasDatabaseName("UQ_Cinemas_Location_Name");
            entity.HasIndex(e => e.LocationId).HasDatabaseName("IX_Cinemas_LocationId");
            entity.HasOne(e => e.Location).WithMany(l => l.Cinemas).HasForeignKey(e => e.LocationId)
                .HasConstraintName("FK_Cinemas_Locations").OnDelete(DeleteBehavior.ClientCascade);
        });
        modelBuilder.Entity<Screen>(entity =>
        {
            entity.ToTable("Screens", Schema);
            entity.HasKey(e => e.ScreenId);
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.TotalCapacity).HasDefaultValue(0);
            entity.Property(e => e.LayoutVersion).HasDefaultValue(1);
            entity.Property(e => e.SeatMatrixJson).HasColumnType("json").IsRequired();
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
            entity.HasIndex(e => new { e.CinemaId, e.Name }).IsUnique().HasDatabaseName("UQ_Screens_Cinema_Name");
            entity.HasIndex(e => e.CinemaId).HasDatabaseName("IX_Screens_CinemaId");
            entity.HasOne(e => e.Cinema).WithMany(c => c.Screens).HasForeignKey(e => e.CinemaId)
                .HasConstraintName("FK_Screens_Cinemas").OnDelete(DeleteBehavior.ClientCascade);
        });
        modelBuilder.Entity<SeatMatrixTemplate>(entity =>
        {
            entity.ToTable("SeatMatrixTemplates", Schema);
            entity.HasKey(e => e.TemplateId);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.TemplateJson).HasColumnType("json").IsRequired();
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
        });
    }
}

public sealed class Location
{
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Region { get; set; }
    public string CountryCode { get; set; } = "GB";
    public string TimeZoneId { get; set; } = "GMT Standard Time";
    public DateTime CreatedAt { get; set; }
    public ICollection<Cinema> Cinemas { get; set; } = [];
}

public sealed class Cinema
{
    public int CinemaId { get; set; }
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? AddressLine1 { get; set; }
    public string? Postcode { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? ExternalPlaceId { get; set; }
    public DateTime CreatedAt { get; set; }
    public Location Location { get; set; } = null!;
    public ICollection<Screen> Screens { get; set; } = [];
}

public sealed class Screen
{
    public int ScreenId { get; set; }
    public int CinemaId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TotalCapacity { get; set; }
    public int LayoutVersion { get; set; }
    public string SeatMatrixJson { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
    public Cinema Cinema { get; set; } = null!;
}

public sealed class SeatMatrixTemplate
{
    public int TemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TemplateJson { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}
