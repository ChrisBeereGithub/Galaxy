using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.CustomerApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameUserToCustomer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The existing primary key was created unnamed, so SQL Server generated its name (PK__Users__<hash>).
            migrationBuilder.Sql("""
                DECLARE @pk sysname = (
                    SELECT name FROM sys.key_constraints
                    WHERE parent_object_id = OBJECT_ID(N'[customer].[Users]') AND type = 'PK');
                DECLARE @pkName nvarchar(300) = N'[customer].' + QUOTENAME(@pk);
                EXEC sp_rename @pkName, N'PK_Customers', 'OBJECT';
                EXEC sp_rename N'[customer].[UQ_Users_NormalizedEmail]', N'UQ_Customers_NormalizedEmail', 'OBJECT';
                EXEC sp_rename N'[customer].[Users]', N'Customers', 'OBJECT';
                EXEC sp_rename N'[customer].[Customers].[UserId]', N'CustomerId', 'COLUMN';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                EXEC sp_rename N'[customer].[Customers].[CustomerId]', N'UserId', 'COLUMN';
                EXEC sp_rename N'[customer].[UQ_Customers_NormalizedEmail]', N'UQ_Users_NormalizedEmail', 'OBJECT';
                EXEC sp_rename N'[customer].[PK_Customers]', N'PK_Users', 'OBJECT';
                EXEC sp_rename N'[customer].[Customers]', N'Users', 'OBJECT';
                """);
        }
    }
}
