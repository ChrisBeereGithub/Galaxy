using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.BookingApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class GuidBookingDomainKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [booking].[Bookings])
                    OR EXISTS (SELECT 1 FROM [booking].[ShowtimeSeatBookings])
                    OR EXISTS (SELECT 1 FROM [booking].[Reservations])
                    OR EXISTS (SELECT 1 FROM [booking].[ReservationSeats])
                    OR EXISTS (SELECT 1 FROM [booking].[CheckoutPayments])
                    OR EXISTS (SELECT 1 FROM [booking].[CheckoutOutboxMessages])
                    OR EXISTS (SELECT 1 FROM [booking].[PaymentCapturedOutboxMessages])
                    THROW 50000, 'GUID domain cutover requires empty booking tables and a fresh Service Bus namespace.', 1;
                """);

            migrationBuilder.DropPrimaryKey("PK_ShowtimeSeatBookings", "ShowtimeSeatBookings", "booking");
            migrationBuilder.DropPrimaryKey("PK_ReservationSeats", "ReservationSeats", "booking");
            migrationBuilder.DropIndex("IX_Bookings_CustomerId", "Bookings", "booking");
            migrationBuilder.DropIndex("IX_Bookings_ShowtimeId", "Bookings", "booking");

            migrationBuilder.DropColumn("ShowtimeId", "ShowtimeSeatBookings", "booking");
            migrationBuilder.DropColumn("ShowtimeId", "Reservations", "booking");
            migrationBuilder.DropColumn("ShowtimeId", "Bookings", "booking");
            migrationBuilder.DropColumn("CustomerId", "Bookings", "booking");

            migrationBuilder.AddColumn<Guid>("ShowtimeId", "ShowtimeSeatBookings", schema: "booking", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("ShowtimeId", "Reservations", schema: "booking", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("ShowtimeId", "Bookings", schema: "booking", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("CustomerId", "Bookings", schema: "booking", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("ShowtimeSeatBookingId", "ShowtimeSeatBookings", schema: "booking", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("ReservationSeatId", "ReservationSeats", schema: "booking", type: "uniqueidentifier", nullable: false);

            migrationBuilder.AddPrimaryKey("PK_ShowtimeSeatBookings", "ShowtimeSeatBookings", "ShowtimeSeatBookingId", "booking");
            migrationBuilder.AddPrimaryKey("PK_ReservationSeats", "ReservationSeats", "ReservationSeatId", "booking");
            migrationBuilder.CreateIndex("IX_Bookings_CustomerId", "Bookings", "CustomerId", "booking");
            migrationBuilder.CreateIndex("IX_Bookings_ShowtimeId", "Bookings", "ShowtimeId", "booking");
            migrationBuilder.CreateIndex("IX_ShowtimeSeatBookings_ShowtimeId_SeatId", "ShowtimeSeatBookings", new[] { "ShowtimeId", "SeatId" }, "booking", unique: true);
            migrationBuilder.CreateIndex("IX_ReservationSeats_BookingId_SeatId", "ReservationSeats", new[] { "BookingId", "SeatId" }, "booking", unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new NotSupportedException("Reverting GUID domain identifiers requires a separate data migration.");
    }
}
