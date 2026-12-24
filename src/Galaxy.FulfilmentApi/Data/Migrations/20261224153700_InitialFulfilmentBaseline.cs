using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.FulfilmentApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialFulfilmentBaseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[fulfilment].[Customers]', N'U') IS NULL
                    THROW 50000, 'Fulfilment baseline requires the existing fulfilment.Customers table.', 1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
