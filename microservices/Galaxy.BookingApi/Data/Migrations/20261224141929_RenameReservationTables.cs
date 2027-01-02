using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.BookingApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameReservationTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(name: "CheckoutReservations", schema: "booking", newName: "Reservations", newSchema: "booking");
            migrationBuilder.RenameTable(name: "CheckoutReservationSeats", schema: "booking", newName: "ReservationSeats", newSchema: "booking");

            migrationBuilder.Sql("EXEC sp_rename N'[booking].[PK_CheckoutReservations]', N'PK_Reservations', N'OBJECT';");
            migrationBuilder.Sql("EXEC sp_rename N'[booking].[PK_CheckoutReservationSeats]', N'PK_ReservationSeats', N'OBJECT';");
            migrationBuilder.Sql("EXEC sp_rename N'[booking].[FK_CheckoutReservations_Bookings_BookingId]', N'FK_Reservations_Bookings_BookingId', N'OBJECT';");
            migrationBuilder.Sql("EXEC sp_rename N'[booking].[FK_CheckoutReservationSeats_CheckoutReservations_BookingId]', N'FK_ReservationSeats_Reservations_BookingId', N'OBJECT';");
            migrationBuilder.Sql("EXEC sp_rename N'[booking].[FK_CheckoutPayments_CheckoutReservations_BookingId]', N'FK_CheckoutPayments_Reservations_BookingId', N'OBJECT';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("EXEC sp_rename N'[booking].[FK_CheckoutPayments_Reservations_BookingId]', N'FK_CheckoutPayments_CheckoutReservations_BookingId', N'OBJECT';");
            migrationBuilder.Sql("EXEC sp_rename N'[booking].[FK_ReservationSeats_Reservations_BookingId]', N'FK_CheckoutReservationSeats_CheckoutReservations_BookingId', N'OBJECT';");
            migrationBuilder.Sql("EXEC sp_rename N'[booking].[FK_Reservations_Bookings_BookingId]', N'FK_CheckoutReservations_Bookings_BookingId', N'OBJECT';");
            migrationBuilder.Sql("EXEC sp_rename N'[booking].[PK_ReservationSeats]', N'PK_CheckoutReservationSeats', N'OBJECT';");
            migrationBuilder.Sql("EXEC sp_rename N'[booking].[PK_Reservations]', N'PK_CheckoutReservations', N'OBJECT';");

            migrationBuilder.RenameTable(name: "ReservationSeats", schema: "booking", newName: "CheckoutReservationSeats", newSchema: "booking");
            migrationBuilder.RenameTable(name: "Reservations", schema: "booking", newName: "CheckoutReservations", newSchema: "booking");
        }
    }
}
