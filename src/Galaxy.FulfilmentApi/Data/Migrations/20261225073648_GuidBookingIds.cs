using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.FulfilmentApi.Data.Migrations;

public partial class GuidBookingIds : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM [fulfilment].[Booking])
                THROW 50000, 'GUID cutover requires an empty fulfilment.Booking table.', 1;
            """);
        migrationBuilder.DropPrimaryKey("PK_Booking", "Booking", "fulfilment");
        migrationBuilder.DropColumn("BookingId", "Booking", "fulfilment");
        migrationBuilder.AddColumn<Guid>("BookingId", "Booking", schema: "fulfilment", type: "uniqueidentifier", nullable: false);
        migrationBuilder.AddPrimaryKey("PK_Booking", "Booking", "BookingId", "fulfilment");
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        throw new NotSupportedException("Reverting GUID booking identifiers requires a separate data migration.");
}
