using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.FulfilmentApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class GuidCustomerIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [fulfilment].[Customers])
                    OR EXISTS (SELECT 1 FROM [fulfilment].[Booking])
                    THROW 50000, 'GUID customer cutover requires empty fulfilment tables and a fresh Service Bus namespace.', 1;

                DECLARE @customerPrimaryKey sysname;
                SELECT @customerPrimaryKey = kc.name
                FROM sys.key_constraints kc
                JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id AND ic.key_ordinal = 1
                JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                WHERE kc.parent_object_id = OBJECT_ID(N'[fulfilment].[Customers]') AND kc.type = 'PK'
                    AND c.name = N'CustomerId'
                    AND (SELECT COUNT(*) FROM sys.index_columns k WHERE k.object_id = kc.parent_object_id AND k.index_id = kc.unique_index_id AND k.key_ordinal > 0) = 1;
                IF @customerPrimaryKey IS NULL
                    THROW 50000, 'Expected fulfilment.Customers to have a primary key on CustomerId.', 1;

                DECLARE @dropCustomerPrimaryKey nvarchar(max) = N'ALTER TABLE [fulfilment].[Customers] DROP CONSTRAINT ' + QUOTENAME(@customerPrimaryKey);
                EXEC sp_executesql @dropCustomerPrimaryKey;
                """);

            migrationBuilder.DropColumn("CustomerId", "Customers", "fulfilment");
            migrationBuilder.AddColumn<Guid>("CustomerId", "Customers", schema: "fulfilment", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddPrimaryKey("PK_Customers", "Customers", "CustomerId", "fulfilment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new NotSupportedException("Reverting GUID customer identifiers requires a separate data migration.");
    }
}
