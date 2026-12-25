using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.ShowtimeApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class GuidShowtimeDomainKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [showtime].[Films])
                    OR EXISTS (SELECT 1 FROM [showtime].[Showtimes])
                    OR EXISTS (SELECT 1 FROM [showtime].[TicketZones])
                    OR EXISTS (SELECT 1 FROM [showtime].[ShowtimeTicketZonePricing])
                    THROW 50000, 'GUID showtime cutover requires empty showtime tables.', 1;
                """);

            migrationBuilder.DropForeignKey("FK_Pricing_Showtimes", "ShowtimeTicketZonePricing", "showtime");
            migrationBuilder.DropForeignKey("FK_Pricing_TicketZones", "ShowtimeTicketZonePricing", "showtime");
            migrationBuilder.DropForeignKey("FK_Showtimes_Films", "Showtimes", "showtime");
            migrationBuilder.DropPrimaryKey("PK_ShowtimeTicketZonePricing", "ShowtimeTicketZonePricing", "showtime");
            migrationBuilder.DropIndex("IX_Showtimes_Film_StartTime", "Showtimes", "showtime");
            migrationBuilder.DropIndex("IX_Showtimes_Screen_StartTime", "Showtimes", "showtime");

            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'[showtime].[TicketZones]') AND name = N'CK_TicketZones_TicketZoneId_Format')
                    ALTER TABLE [showtime].[TicketZones] DROP CONSTRAINT [CK_TicketZones_TicketZoneId_Format];
                """);

            migrationBuilder.Sql("""
                DECLARE @tableName sysname, @columnName sysname, @constraintName sysname, @sql nvarchar(max);
                DECLARE keysToReplace CURSOR LOCAL FAST_FORWARD FOR
                    SELECT v.tableName, v.columnName FROM (VALUES
                        (N'Films', N'FilmId'), (N'Showtimes', N'ShowtimeId'), (N'TicketZones', N'TicketZoneId')
                    ) AS v(tableName, columnName);
                OPEN keysToReplace;
                FETCH NEXT FROM keysToReplace INTO @tableName, @columnName;
                WHILE @@FETCH_STATUS = 0
                BEGIN
                    SET @constraintName = NULL;
                    SELECT @constraintName = kc.name
                    FROM sys.key_constraints kc
                    JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id AND ic.key_ordinal = 1
                    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                    WHERE kc.parent_object_id = OBJECT_ID(N'[showtime].' + QUOTENAME(@tableName)) AND kc.type = 'PK'
                        AND c.name = @columnName
                        AND (SELECT COUNT(*) FROM sys.index_columns k WHERE k.object_id = kc.parent_object_id AND k.index_id = kc.unique_index_id AND k.key_ordinal > 0) = 1;
                    IF @constraintName IS NULL
                        THROW 50000, 'Expected a single-column primary key on a showtime table.', 1;
                    SET @sql = N'ALTER TABLE [showtime].' + QUOTENAME(@tableName) + N' DROP CONSTRAINT ' + QUOTENAME(@constraintName);
                    EXEC sp_executesql @sql;
                    FETCH NEXT FROM keysToReplace INTO @tableName, @columnName;
                END;
                CLOSE keysToReplace;
                DEALLOCATE keysToReplace;
                """);

            migrationBuilder.DropColumn("FilmId", "Films", "showtime");
            migrationBuilder.DropColumn("ShowtimeId", "Showtimes", "showtime");
            migrationBuilder.DropColumn("FilmId", "Showtimes", "showtime");
            migrationBuilder.DropColumn("ScreenId", "Showtimes", "showtime");
            migrationBuilder.DropColumn("TicketZoneId", "TicketZones", "showtime");
            migrationBuilder.DropColumn("ShowtimeId", "ShowtimeTicketZonePricing", "showtime");
            migrationBuilder.DropColumn("TicketZoneId", "ShowtimeTicketZonePricing", "showtime");

            migrationBuilder.AddColumn<Guid>("FilmId", "Films", schema: "showtime", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("ShowtimeId", "Showtimes", schema: "showtime", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("FilmId", "Showtimes", schema: "showtime", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("ScreenId", "Showtimes", schema: "showtime", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("TicketZoneId", "TicketZones", schema: "showtime", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("ShowtimeId", "ShowtimeTicketZonePricing", schema: "showtime", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("TicketZoneId", "ShowtimeTicketZonePricing", schema: "showtime", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("ShowtimeTicketZonePricingId", "ShowtimeTicketZonePricing", schema: "showtime", type: "uniqueidentifier", nullable: false);

            migrationBuilder.AddPrimaryKey("PK_Films", "Films", "FilmId", "showtime");
            migrationBuilder.AddPrimaryKey("PK_Showtimes", "Showtimes", "ShowtimeId", "showtime");
            migrationBuilder.AddPrimaryKey("PK_TicketZones", "TicketZones", "TicketZoneId", "showtime");
            migrationBuilder.AddPrimaryKey("PK_ShowtimeTicketZonePricing", "ShowtimeTicketZonePricing", "ShowtimeTicketZonePricingId", "showtime");
            migrationBuilder.CreateIndex("IX_Showtimes_Film_StartTime", "Showtimes", new[] { "FilmId", "StartTimeUtc" }, "showtime");
            migrationBuilder.CreateIndex("IX_Showtimes_Screen_StartTime", "Showtimes", new[] { "ScreenId", "StartTimeUtc" }, "showtime");
            migrationBuilder.CreateIndex("IX_ShowtimeTicketZonePricing_ShowtimeId_TicketZoneId_TicketCategory", "ShowtimeTicketZonePricing", new[] { "ShowtimeId", "TicketZoneId", "TicketCategory" }, "showtime", unique: true);
            migrationBuilder.CreateIndex("IX_ShowtimeTicketZonePricing_TicketZoneId", "ShowtimeTicketZonePricing", "TicketZoneId", "showtime");
            migrationBuilder.AddForeignKey("FK_Showtimes_Films", "Showtimes", "FilmId", "Films", "showtime", "showtime", "FilmId");
            migrationBuilder.AddForeignKey("FK_Pricing_Showtimes", "ShowtimeTicketZonePricing", "ShowtimeId", "Showtimes", "showtime", "showtime", "ShowtimeId");
            migrationBuilder.AddForeignKey("FK_Pricing_TicketZones", "ShowtimeTicketZonePricing", "TicketZoneId", "TicketZones", "showtime", "showtime", "TicketZoneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new NotSupportedException("Reverting GUID domain identifiers requires a separate data migration.");
    }
}
