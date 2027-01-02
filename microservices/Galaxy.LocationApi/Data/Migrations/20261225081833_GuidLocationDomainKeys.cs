using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.LocationApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class GuidLocationDomainKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [location].[Locations])
                    OR EXISTS (SELECT 1 FROM [location].[Cinemas])
                    OR EXISTS (SELECT 1 FROM [location].[Screens])
                    OR EXISTS (SELECT 1 FROM [location].[SeatMatrixTemplates])
                    THROW 50000, 'GUID location cutover requires empty location tables.', 1;
                """);

            migrationBuilder.Sql("""
                CREATE TABLE #LocationSpatialIndex ([present] bit NOT NULL);
                IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'[location].[Cinemas]') AND type = 4)
                BEGIN
                    IF (SELECT COUNT(*) FROM sys.indexes WHERE object_id = OBJECT_ID(N'[location].[Cinemas]') AND type = 4) <> 1
                        OR NOT EXISTS (
                            SELECT 1 FROM sys.indexes i
                            JOIN sys.spatial_index_tessellations t ON t.object_id = i.object_id AND t.index_id = i.index_id
                            JOIN sys.data_spaces ds ON ds.data_space_id = i.data_space_id
                            JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
                            JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                            WHERE i.object_id = OBJECT_ID(N'[location].[Cinemas]') AND i.name = N'SIX_Cinemas_Coordinates'
                                AND c.name = N'Coordinates' AND t.tessellation_scheme = 'GEOGRAPHY_AUTO_GRID'
                                AND t.cells_per_object = 12 AND i.fill_factor = 0 AND i.is_padded = 0
                                AND i.allow_row_locks = 1 AND i.allow_page_locks = 1 AND i.is_disabled = 0 AND ds.name = N'PRIMARY')
                        THROW 50000, 'Unexpected cinema spatial index configuration; review the migration.', 1;
                    INSERT #LocationSpatialIndex VALUES (1);
                    DROP INDEX [SIX_Cinemas_Coordinates] ON [location].[Cinemas];
                END;
                """);

            migrationBuilder.DropForeignKey("FK_Screens_Cinemas", "Screens", "location");
            migrationBuilder.DropForeignKey("FK_Cinemas_Locations", "Cinemas", "location");
            migrationBuilder.DropIndex("IX_Cinemas_LocationId", "Cinemas", "location");
            migrationBuilder.DropIndex("IX_Screens_CinemaId", "Screens", "location");

            migrationBuilder.Sql("""
                CREATE TABLE #LocationUniqueKeys ([tableName] sysname NOT NULL, [indexName] sysname NOT NULL, [isConstraint] bit NOT NULL);
                INSERT #LocationUniqueKeys
                SELECT t.name, i.name, i.is_unique_constraint
                FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id
                WHERE t.schema_id = SCHEMA_ID(N'location') AND i.is_unique = 1
                    AND i.type = 2 AND i.is_disabled = 0 AND i.has_filter = 0
                    AND (SELECT COUNT(*) FROM sys.index_columns ic WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.key_ordinal > 0) = 2
                    AND NOT EXISTS (SELECT 1 FROM sys.index_columns ic WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 1)
                    AND EXISTS (SELECT 1 FROM sys.index_columns ic JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                                WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.key_ordinal = 1
                                    AND c.name = CASE WHEN t.name = N'Cinemas' THEN N'LocationId' ELSE N'CinemaId' END)
                    AND EXISTS (SELECT 1 FROM sys.index_columns ic JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                                WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.key_ordinal = 2 AND c.name = N'Name')
                    AND ((t.name = N'Cinemas' AND i.name = N'UQ_Cinemas_Location_Name')
                      OR (t.name = N'Screens' AND i.name = N'UQ_Screens_Cinema_Name'));
                IF (SELECT COUNT(*) FROM #LocationUniqueKeys) <> 2
                    THROW 50000, 'Expected cinema and screen uniqueness rules are missing or differ.', 1;
                DECLARE @tableName sysname, @indexName sysname, @isConstraint bit, @sql nvarchar(max);
                DECLARE uniqueKeys CURSOR LOCAL FAST_FORWARD FOR SELECT tableName, indexName, isConstraint FROM #LocationUniqueKeys;
                OPEN uniqueKeys;
                FETCH NEXT FROM uniqueKeys INTO @tableName, @indexName, @isConstraint;
                WHILE @@FETCH_STATUS = 0
                BEGIN
                    SET @sql = CASE WHEN @isConstraint = 1
                        THEN N'ALTER TABLE [location].' + QUOTENAME(@tableName) + N' DROP CONSTRAINT ' + QUOTENAME(@indexName)
                        ELSE N'DROP INDEX ' + QUOTENAME(@indexName) + N' ON [location].' + QUOTENAME(@tableName) END;
                    EXEC sp_executesql @sql;
                    FETCH NEXT FROM uniqueKeys INTO @tableName, @indexName, @isConstraint;
                END;
                CLOSE uniqueKeys;
                DEALLOCATE uniqueKeys;
                """);

            migrationBuilder.Sql("""
                DECLARE @pkTableName sysname, @pkColumnName sysname, @constraintName sysname, @pkSql nvarchar(max);
                DECLARE keysToReplace CURSOR LOCAL FAST_FORWARD FOR
                    SELECT v.tableName, v.columnName FROM (VALUES
                        (N'Locations', N'LocationId'), (N'Cinemas', N'CinemaId'),
                        (N'Screens', N'ScreenId'), (N'SeatMatrixTemplates', N'TemplateId')
                    ) AS v(tableName, columnName);
                OPEN keysToReplace;
                FETCH NEXT FROM keysToReplace INTO @pkTableName, @pkColumnName;
                WHILE @@FETCH_STATUS = 0
                BEGIN
                    SET @constraintName = NULL;
                    SELECT @constraintName = kc.name
                    FROM sys.key_constraints kc
                    JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id AND ic.key_ordinal = 1
                    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                    WHERE kc.parent_object_id = OBJECT_ID(N'[location].' + QUOTENAME(@pkTableName)) AND kc.type = 'PK'
                        AND c.name = @pkColumnName
                        AND (SELECT COUNT(*) FROM sys.index_columns k WHERE k.object_id = kc.parent_object_id AND k.index_id = kc.unique_index_id AND k.key_ordinal > 0) = 1;
                    IF @constraintName IS NULL
                        THROW 50000, 'Expected a single-column primary key on a location table.', 1;
                    SET @pkSql = N'ALTER TABLE [location].' + QUOTENAME(@pkTableName) + N' DROP CONSTRAINT ' + QUOTENAME(@constraintName);
                    EXEC sp_executesql @pkSql;
                    FETCH NEXT FROM keysToReplace INTO @pkTableName, @pkColumnName;
                END;
                CLOSE keysToReplace;
                DEALLOCATE keysToReplace;
                """);

            migrationBuilder.DropColumn("LocationId", "Locations", "location");
            migrationBuilder.DropColumn("CinemaId", "Cinemas", "location");
            migrationBuilder.DropColumn("LocationId", "Cinemas", "location");
            migrationBuilder.DropColumn("ScreenId", "Screens", "location");
            migrationBuilder.DropColumn("CinemaId", "Screens", "location");
            migrationBuilder.DropColumn("TemplateId", "SeatMatrixTemplates", "location");

            migrationBuilder.AddColumn<Guid>("LocationId", "Locations", schema: "location", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("CinemaId", "Cinemas", schema: "location", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("LocationId", "Cinemas", schema: "location", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("ScreenId", "Screens", schema: "location", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("CinemaId", "Screens", schema: "location", type: "uniqueidentifier", nullable: false);
            migrationBuilder.AddColumn<Guid>("TemplateId", "SeatMatrixTemplates", schema: "location", type: "uniqueidentifier", nullable: false);

            migrationBuilder.AddPrimaryKey("PK_Locations", "Locations", "LocationId", "location");
            migrationBuilder.AddPrimaryKey("PK_Cinemas", "Cinemas", "CinemaId", "location");
            migrationBuilder.AddPrimaryKey("PK_Screens", "Screens", "ScreenId", "location");
            migrationBuilder.AddPrimaryKey("PK_SeatMatrixTemplates", "SeatMatrixTemplates", "TemplateId", "location");
            migrationBuilder.CreateIndex("IX_Cinemas_LocationId", "Cinemas", "LocationId", "location");
            migrationBuilder.CreateIndex("IX_Screens_CinemaId", "Screens", "CinemaId", "location");
            migrationBuilder.Sql("""
                DECLARE @restoreTableName sysname, @restoreIndexName sysname, @restoreIsConstraint bit, @restoreSql nvarchar(max), @columns nvarchar(200);
                DECLARE restoreUniqueKeys CURSOR LOCAL FAST_FORWARD FOR SELECT tableName, indexName, isConstraint FROM #LocationUniqueKeys;
                OPEN restoreUniqueKeys;
                FETCH NEXT FROM restoreUniqueKeys INTO @restoreTableName, @restoreIndexName, @restoreIsConstraint;
                WHILE @@FETCH_STATUS = 0
                BEGIN
                    SET @columns = CASE WHEN @restoreTableName = N'Cinemas' THEN N'[LocationId], [Name]' ELSE N'[CinemaId], [Name]' END;
                    SET @restoreSql = CASE WHEN @restoreIsConstraint = 1
                        THEN N'ALTER TABLE [location].' + QUOTENAME(@restoreTableName) + N' ADD CONSTRAINT ' + QUOTENAME(@restoreIndexName) + N' UNIQUE (' + @columns + N')'
                        ELSE N'CREATE UNIQUE INDEX ' + QUOTENAME(@restoreIndexName) + N' ON [location].' + QUOTENAME(@restoreTableName) + N' (' + @columns + N')' END;
                    EXEC sp_executesql @restoreSql;
                    FETCH NEXT FROM restoreUniqueKeys INTO @restoreTableName, @restoreIndexName, @restoreIsConstraint;
                END;
                CLOSE restoreUniqueKeys;
                DEALLOCATE restoreUniqueKeys;
                DROP TABLE #LocationUniqueKeys;
                IF EXISTS (SELECT 1 FROM #LocationSpatialIndex)
                    EXEC(N'CREATE SPATIAL INDEX [SIX_Cinemas_Coordinates] ON [location].[Cinemas] ([Coordinates]) USING GEOGRAPHY_AUTO_GRID WITH (CELLS_PER_OBJECT = 12) ON [PRIMARY]');
                DROP TABLE #LocationSpatialIndex;
                """);
            migrationBuilder.AddForeignKey("FK_Cinemas_Locations", "Cinemas", "LocationId", "Locations", "location", "location", "LocationId");
            migrationBuilder.AddForeignKey("FK_Screens_Cinemas", "Screens", "CinemaId", "Cinemas", "location", "location", "CinemaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new NotSupportedException("Reverting GUID domain identifiers requires a separate data migration.");
    }
}
