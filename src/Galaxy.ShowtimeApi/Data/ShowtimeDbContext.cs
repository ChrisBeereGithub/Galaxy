using Microsoft.EntityFrameworkCore;

namespace Galaxy.ShowtimeApi.Data;

public sealed class ShowtimeDbContext(DbContextOptions<ShowtimeDbContext> options) : DbContext(options)
{
    public const string Schema = "showtime";

    public DbSet<Film> Films => Set<Film>();
    public DbSet<Showtime> Showtimes => Set<Showtime>();
    public DbSet<TicketZone> TicketZones => Set<TicketZone>();
    public DbSet<ShowtimeTicketZonePricing> ShowtimeTicketZonePricing => Set<ShowtimeTicketZonePricing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<Film>(entity =>
        {
            entity.ToTable("Films", Schema);
            entity.HasKey(e => e.FilmId);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.AgeRating).HasMaxLength(10).IsUnicode(false).IsRequired();
            entity.Property(e => e.ReleaseDate).HasColumnType("date");
            entity.Property(e => e.PosterUrl).HasMaxLength(500).IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
        });
        modelBuilder.Entity<Showtime>(entity =>
        {
            entity.ToTable("Showtimes", Schema);
            entity.HasKey(e => e.ShowtimeId);
            entity.Property(e => e.StartTimeUtc).HasColumnType("datetime2(0)");
            entity.Property(e => e.EndTimeUtc).HasColumnType("datetime2(0)");
            entity.Property(e => e.Format).HasMaxLength(20).IsUnicode(false).HasDefaultValue("2D");
            entity.Property(e => e.AudioLanguage).HasMaxLength(10).IsUnicode(false).HasDefaultValue("EN");
            entity.Property(e => e.HasSubtitles).HasDefaultValue(false);
            entity.Property(e => e.HasAudioDescription).HasDefaultValue(false);
            entity.Property(e => e.Status).HasMaxLength(20).IsUnicode(false).HasDefaultValue("SCHEDULED");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
            entity.HasIndex(e => new { e.ScreenId, e.StartTimeUtc }).HasDatabaseName("IX_Showtimes_Screen_StartTime");
            entity.HasIndex(e => new { e.FilmId, e.StartTimeUtc }).HasDatabaseName("IX_Showtimes_Film_StartTime");
            entity.HasOne(e => e.Film).WithMany(f => f.Showtimes).HasForeignKey(e => e.FilmId)
                .HasConstraintName("FK_Showtimes_Films").OnDelete(DeleteBehavior.ClientCascade);
        });
        modelBuilder.Entity<TicketZone>(entity =>
        {
            entity.ToTable("TicketZones", Schema);
            entity.HasKey(e => e.TicketZoneId);
            entity.Property(e => e.TicketZoneId).HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
            entity.HasIndex(e => e.Name).IsUnique().HasDatabaseName("UQ_TicketZones_Name");
        });
        modelBuilder.Entity<ShowtimeTicketZonePricing>(entity =>
        {
            entity.ToTable("ShowtimeTicketZonePricing", Schema);
            entity.HasKey(e => new { e.ShowtimeId, e.TicketZoneId, e.TicketCategory }).HasName("PK_ShowtimeTicketZonePricing");
            entity.Property(e => e.TicketZoneId).HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.TicketCategory).HasMaxLength(20).IsUnicode(false);
            entity.Property(e => e.Price).HasColumnType("decimal(6,2)");
            entity.HasOne(e => e.Showtime).WithMany(s => s.ZonePricing).HasForeignKey(e => e.ShowtimeId)
                .HasConstraintName("FK_Pricing_Showtimes").OnDelete(DeleteBehavior.ClientCascade);
            entity.HasOne(e => e.TicketZone).WithMany(z => z.ShowtimePricing).HasForeignKey(e => e.TicketZoneId)
                .HasConstraintName("FK_Pricing_TicketZones").OnDelete(DeleteBehavior.ClientCascade);
        });
    }
}

public sealed class Film
{
    public int FilmId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Synopsis { get; set; }
    public int RuntimeMinutes { get; set; }
    public string AgeRating { get; set; } = string.Empty;
    public DateOnly? ReleaseDate { get; set; }
    public string? PosterUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<Showtime> Showtimes { get; set; } = [];
}

public sealed class Showtime
{
    public int ShowtimeId { get; set; }
    public int ScreenId { get; set; }
    public int FilmId { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
    public string Format { get; set; } = "2D";
    public string AudioLanguage { get; set; } = "EN";
    public bool HasSubtitles { get; set; }
    public bool HasAudioDescription { get; set; }
    public string Status { get; set; } = "SCHEDULED";
    public DateTime CreatedAt { get; set; }
    public Film Film { get; set; } = null!;
    public ICollection<ShowtimeTicketZonePricing> ZonePricing { get; set; } = [];
}

public sealed class TicketZone
{
    public string TicketZoneId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<ShowtimeTicketZonePricing> ShowtimePricing { get; set; } = [];
}

public sealed class ShowtimeTicketZonePricing
{
    public int ShowtimeId { get; set; }
    public string TicketZoneId { get; set; } = string.Empty;
    public string TicketCategory { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Showtime Showtime { get; set; } = null!;
    public TicketZone TicketZone { get; set; } = null!;
}
