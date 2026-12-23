using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.ShowtimeApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialBaseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[showtime].[Films]', N'U') IS NULL
                    OR OBJECT_ID(N'[showtime].[Showtimes]', N'U') IS NULL
                    OR OBJECT_ID(N'[showtime].[TicketZones]', N'U') IS NULL
                    OR OBJECT_ID(N'[showtime].[ShowtimeTicketZonePricing]', N'U') IS NULL
                    THROW 50000, 'Showtime baseline requires existing showtime tables.', 1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
