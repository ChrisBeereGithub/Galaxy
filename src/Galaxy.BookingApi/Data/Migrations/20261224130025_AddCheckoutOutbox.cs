using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.BookingApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckoutOutbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CheckoutOutboxMessages",
                schema: "booking",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NextAttemptAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AttemptCount = table.Column<int>(type: "int", nullable: false),
                    LeaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LeaseUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastError = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheckoutOutboxMessages", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_CheckoutOutboxMessages_CheckoutPayments_BookingId",
                        column: x => x.BookingId,
                        principalSchema: "booking",
                        principalTable: "CheckoutPayments",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CheckoutOutboxMessages_Status_NextAttemptAt",
                schema: "booking",
                table: "CheckoutOutboxMessages",
                columns: new[] { "Status", "NextAttemptAt" });

            migrationBuilder.Sql("""
                INSERT INTO [booking].[CheckoutOutboxMessages]
                    ([BookingId], [MessageId], [Status], [CreatedAt], [NextAttemptAt], [AttemptCount])
                SELECT [BookingId], [MessageId], 'PENDING', SYSUTCDATETIME(), SYSUTCDATETIME(), 0
                FROM [booking].[CheckoutPayments]
                WHERE [QueuePublishedAt] IS NULL
                  AND [Status] IN ('AUTHORIZED', 'CAPTURE_PENDING', 'READY_FOR_CAPTURE');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CheckoutOutboxMessages",
                schema: "booking");
        }
    }
}
