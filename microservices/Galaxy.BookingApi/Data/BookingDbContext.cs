using Microsoft.EntityFrameworkCore;

namespace Galaxy.BookingApi.Data;

public sealed class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
{
    public const string Schema = "booking";

    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<ShowtimeSeatBooking> ShowtimeSeatBookings => Set<ShowtimeSeatBooking>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationSeat> ReservationSeats => Set<ReservationSeat>();
    public DbSet<CheckoutPayment> CheckoutPayments => Set<CheckoutPayment>();
    public DbSet<CheckoutOutboxMessage> CheckoutOutboxMessages => Set<CheckoutOutboxMessage>();
    public DbSet<PaymentCapturedOutboxMessage> PaymentCapturedOutboxMessages => Set<PaymentCapturedOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("Bookings", Schema);
            entity.HasKey(e => e.BookingId);
            entity.Property(e => e.BookingReference).HasColumnType("varchar(12)").IsUnicode(false).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(8,2)").HasDefaultValue(0.00m);
            entity.Property(e => e.ExpiresAt).HasColumnType("datetime2(0)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("sysutcdatetime()").ValueGeneratedOnAdd();
            entity.HasIndex(e => e.BookingReference).IsUnique().HasDatabaseName("UQ_Bookings_Reference");
            entity.HasIndex(e => e.CustomerId).HasDatabaseName("IX_Bookings_CustomerId");
            entity.HasIndex(e => e.ShowtimeId).HasDatabaseName("IX_Bookings_ShowtimeId");
        });
        modelBuilder.Entity<ShowtimeSeatBooking>(entity =>
        {
            entity.ToTable("ShowtimeSeatBookings", Schema);
            entity.HasKey(e => e.ShowtimeSeatBookingId).HasName("PK_ShowtimeSeatBookings");
            entity.HasIndex(e => new { e.ShowtimeId, e.SeatId }).IsUnique();
            entity.Property(e => e.SeatId).HasMaxLength(10).IsUnicode(false).IsRequired();
            entity.Property(e => e.TicketCategory).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.Property(e => e.PricePaid).HasColumnType("decimal(6,2)").IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.HasIndex(e => e.BookingId).HasDatabaseName("IX_SeatBookings_BookingId");
            entity.HasOne(e => e.Booking).WithMany(b => b.SeatBookings).HasForeignKey(e => e.BookingId)
                .HasConstraintName("FK_SeatBookings_Bookings").OnDelete(DeleteBehavior.ClientCascade);
        });
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("Reservations", Schema);
            entity.HasKey(e => e.BookingId);
            entity.Property(e => e.Amount).HasColumnType("decimal(8,2)");
            entity.HasOne<Booking>().WithOne().HasForeignKey<Reservation>(e => e.BookingId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ReservationSeat>(entity =>
        {
            entity.ToTable("ReservationSeats", Schema);
            entity.HasKey(e => e.ReservationSeatId);
            entity.HasIndex(e => new { e.BookingId, e.SeatId }).IsUnique();
            entity.Property(e => e.SeatId).HasMaxLength(10).IsUnicode(false).IsRequired();
            entity.Property(e => e.TicketCategory).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.Property(e => e.Price).HasColumnType("decimal(6,2)");
            entity.HasOne<Reservation>().WithMany().HasForeignKey(e => e.BookingId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<CheckoutPayment>(entity =>
        {
            entity.ToTable("CheckoutPayments", Schema);
            entity.HasKey(e => e.BookingId);
            entity.HasIndex(e => e.MessageId).IsUnique();
            entity.Property(e => e.Status).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.Property(e => e.Amount).HasColumnType("decimal(8,2)");
            entity.HasOne<Reservation>().WithOne().HasForeignKey<CheckoutPayment>(e => e.BookingId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<CheckoutOutboxMessage>(entity =>
        {
            entity.ToTable("CheckoutOutboxMessages", Schema);
            entity.HasKey(e => e.BookingId);
            entity.Property(e => e.Status).HasMaxLength(20).IsUnicode(false).IsRequired();
            entity.Property(e => e.LastError).HasMaxLength(100);
            entity.HasIndex(e => new { e.Status, e.NextAttemptAt });
            entity.HasOne<CheckoutPayment>().WithOne().HasForeignKey<CheckoutOutboxMessage>(e => e.BookingId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<PaymentCapturedOutboxMessage>(entity =>
        {
            entity.ToTable("PaymentCapturedOutboxMessages", Schema);
            entity.HasKey(e => e.EventId);
            entity.HasIndex(e => e.BookingId).IsUnique();
            entity.HasIndex(e => new { e.PublishedAt, e.NextAttemptAt });
            entity.Property(e => e.Payload).IsRequired();
            entity.Property(e => e.LastError).HasMaxLength(100);
            entity.HasOne<CheckoutPayment>().WithOne().HasForeignKey<PaymentCapturedOutboxMessage>(e => e.BookingId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
