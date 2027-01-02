using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.BookingApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class SnapshotCheckoutSeats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [booking].[CheckoutReservations])
                    THROW 50000, 'Existing simulated reservations require reconciliation before adding seat snapshots.', 1;
                """);

            migrationBuilder.AddColumn<int>(
                name: "ShowtimeId",
                schema: "booking",
                table: "CheckoutReservations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CheckoutReservationSeats",
                schema: "booking",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    SeatId = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    TicketCategory = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(6,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheckoutReservationSeats", x => new { x.BookingId, x.SeatId });
                    table.ForeignKey(
                        name: "FK_CheckoutReservationSeats_CheckoutReservations_BookingId",
                        column: x => x.BookingId,
                        principalSchema: "booking",
                        principalTable: "CheckoutReservations",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CheckoutReservationSeats",
                schema: "booking");

            migrationBuilder.DropColumn(
                name: "ShowtimeId",
                schema: "booking",
                table: "CheckoutReservations");
        }
    }
}
