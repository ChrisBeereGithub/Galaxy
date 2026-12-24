using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.BookingApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class TrackCheckoutQueue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "QueueCompletedAt",
                schema: "booking",
                table: "CheckoutPayments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "QueuePublishedAt",
                schema: "booking",
                table: "CheckoutPayments",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QueueCompletedAt",
                schema: "booking",
                table: "CheckoutPayments");

            migrationBuilder.DropColumn(
                name: "QueuePublishedAt",
                schema: "booking",
                table: "CheckoutPayments");
        }
    }
}
