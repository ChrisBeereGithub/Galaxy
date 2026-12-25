using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.FulfilmentApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BookingReference",
                schema: "fulfilment",
                table: "Booking",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true);

            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [fulfilment].[Booking] WHERE ISJSON([Payload]) <> 1)
                    THROW 50000, 'Cannot backfill booking references from invalid fulfilment payloads.', 1;
                IF EXISTS (SELECT 1 FROM [fulfilment].[Booking] AS b
                    WHERE (SELECT COUNT(*) FROM OPENJSON(b.[Payload]) WHERE [key] = 'BookingReference') <> 1
                       OR NOT EXISTS (SELECT 1 FROM OPENJSON(b.[Payload])
                           WHERE [key] = 'BookingReference' AND [type] = 1
                             AND DATALENGTH([value]) BETWEEN 16 AND 24 AND LEN(LTRIM(RTRIM([value]))) > 0))
                    THROW 50000, 'Cannot backfill an invalid fulfilment booking reference.', 1;
                EXEC(N'UPDATE [fulfilment].[Booking]
                    SET [BookingReference] = JSON_VALUE([Payload], ''$.BookingReference'');');
                """);

            migrationBuilder.AlterColumn<string>(
                name: "BookingReference",
                schema: "fulfilment",
                table: "Booking",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(12)",
                oldMaxLength: 12,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingReference",
                schema: "fulfilment",
                table: "Booking");
        }
    }
}
