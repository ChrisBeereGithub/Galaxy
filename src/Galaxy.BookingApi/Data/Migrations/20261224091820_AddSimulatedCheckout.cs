using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.BookingApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSimulatedCheckout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CheckoutReservations",
                schema: "booking",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    SeatCount = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(8,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheckoutReservations", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_CheckoutReservations_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalSchema: "booking",
                        principalTable: "Bookings",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CheckoutPayments",
                schema: "booking",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    CaptureShouldFail = table.Column<bool>(type: "bit", nullable: false),
                    LastDispatchedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheckoutPayments", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_CheckoutPayments_CheckoutReservations_BookingId",
                        column: x => x.BookingId,
                        principalSchema: "booking",
                        principalTable: "CheckoutReservations",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CheckoutPayments_MessageId",
                schema: "booking",
                table: "CheckoutPayments",
                column: "MessageId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CheckoutPayments",
                schema: "booking");

            migrationBuilder.DropTable(
                name: "CheckoutReservations",
                schema: "booking");
        }
    }
}
