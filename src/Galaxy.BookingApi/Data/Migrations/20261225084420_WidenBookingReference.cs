using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.BookingApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class WidenBookingReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DECLARE @referenceObjectId int = OBJECT_ID(N'[booking].[Bookings]');
                DECLARE @referenceColumnId int = COLUMNPROPERTY(@referenceObjectId, N'BookingReference', 'ColumnId');
                DECLARE @referenceIsConstraint bit;
                SELECT @referenceIsConstraint = i.is_unique_constraint
                FROM sys.indexes i
                JOIN sys.data_spaces ds ON ds.data_space_id = i.data_space_id
                WHERE i.object_id = @referenceObjectId AND i.name = N'UQ_Bookings_Reference'
                    AND i.is_unique = 1 AND i.type = 2 AND i.is_disabled = 0 AND i.has_filter = 0
                    AND i.is_padded = 0 AND i.fill_factor = 0 AND i.ignore_dup_key = 0
                    AND i.allow_row_locks = 1 AND i.allow_page_locks = 1 AND ds.name = N'PRIMARY'
                    AND (SELECT COUNT(*) FROM sys.index_columns ic WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.key_ordinal > 0) = 1
                    AND NOT EXISTS (SELECT 1 FROM sys.index_columns ic WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 1)
                    AND EXISTS (SELECT 1 FROM sys.index_columns ic WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
                        AND ic.key_ordinal = 1 AND ic.column_id = @referenceColumnId AND ic.is_descending_key = 0);
                IF @referenceIsConstraint IS NULL
                    THROW 50000, 'Expected booking reference uniqueness rule is missing or differs; review the migration.', 1;
                IF EXISTS (SELECT 1 FROM sys.check_constraints cc
                    WHERE cc.parent_object_id = @referenceObjectId AND (cc.parent_column_id = @referenceColumnId
                        OR EXISTS (SELECT 1 FROM sys.sql_expression_dependencies d WHERE d.referencing_id = cc.object_id
                            AND d.referenced_id = @referenceObjectId AND d.referenced_minor_id = @referenceColumnId)))
                    THROW 50000, 'Booking reference has a check constraint; review it before widening the column.', 1;

                IF @referenceIsConstraint = 1
                    ALTER TABLE [booking].[Bookings] DROP CONSTRAINT [UQ_Bookings_Reference];
                ELSE
                    DROP INDEX [UQ_Bookings_Reference] ON [booking].[Bookings];

                ALTER TABLE [booking].[Bookings] ALTER COLUMN [BookingReference] varchar(12) NOT NULL;

                IF @referenceIsConstraint = 1
                    ALTER TABLE [booking].[Bookings] ADD CONSTRAINT [UQ_Bookings_Reference] UNIQUE ([BookingReference]);
                ELSE
                    CREATE UNIQUE INDEX [UQ_Bookings_Reference] ON [booking].[Bookings] ([BookingReference]);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) =>
            throw new System.NotSupportedException("Reverting booking reference width requires a separate data migration.");
    }
}
