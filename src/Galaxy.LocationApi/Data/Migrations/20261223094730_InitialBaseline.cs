using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.LocationApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialBaseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[location].[Locations]', N'U') IS NULL
                    OR OBJECT_ID(N'[location].[Cinemas]', N'U') IS NULL
                    OR OBJECT_ID(N'[location].[Screens]', N'U') IS NULL
                    OR OBJECT_ID(N'[location].[SeatMatrixTemplates]', N'U') IS NULL
                    THROW 50000, 'Location baseline requires existing location tables.', 1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
