using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Galaxy.BookingApi.Data.Migrations;

public partial class GuidBookingIds : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM [booking].[Bookings])
                OR EXISTS (SELECT 1 FROM [booking].[ShowtimeSeatBookings])
                OR EXISTS (SELECT 1 FROM [booking].[Reservations])
                OR EXISTS (SELECT 1 FROM [booking].[ReservationSeats])
                OR EXISTS (SELECT 1 FROM [booking].[CheckoutPayments])
                OR EXISTS (SELECT 1 FROM [booking].[CheckoutOutboxMessages])
                OR EXISTS (SELECT 1 FROM [booking].[PaymentCapturedOutboxMessages])
                THROW 50000, 'GUID cutover requires empty booking tables and a fresh Service Bus namespace.', 1;
            """);

        migrationBuilder.DropForeignKey("FK_SeatBookings_Bookings", "ShowtimeSeatBookings", "booking");
        migrationBuilder.DropForeignKey("FK_Reservations_Bookings_BookingId", "Reservations", "booking");
        migrationBuilder.DropForeignKey("FK_ReservationSeats_Reservations_BookingId", "ReservationSeats", "booking");
        migrationBuilder.DropForeignKey("FK_CheckoutPayments_Reservations_BookingId", "CheckoutPayments", "booking");
        migrationBuilder.DropForeignKey("FK_CheckoutOutboxMessages_CheckoutPayments_BookingId", "CheckoutOutboxMessages", "booking");
        migrationBuilder.DropForeignKey("FK_PaymentCapturedOutboxMessages_CheckoutPayments_BookingId", "PaymentCapturedOutboxMessages", "booking");
        migrationBuilder.DropIndex("IX_SeatBookings_BookingId", "ShowtimeSeatBookings", "booking");
        migrationBuilder.DropIndex("IX_PaymentCapturedOutboxMessages_BookingId", "PaymentCapturedOutboxMessages", "booking");
        migrationBuilder.DropPrimaryKey("PK_ReservationSeats", "ReservationSeats", "booking");
        migrationBuilder.DropPrimaryKey("PK_Reservations", "Reservations", "booking");
        migrationBuilder.DropPrimaryKey("PK_CheckoutPayments", "CheckoutPayments", "booking");
        migrationBuilder.DropPrimaryKey("PK_CheckoutOutboxMessages", "CheckoutOutboxMessages", "booking");
        migrationBuilder.Sql("""
            DECLARE @bookingPrimaryKey sysname;
            SELECT @bookingPrimaryKey = kc.[name]
            FROM sys.key_constraints AS kc
            WHERE kc.[parent_object_id] = OBJECT_ID(N'[booking].[Bookings]')
                AND kc.[type] = 'PK'
                AND (SELECT COUNT(*) FROM sys.index_columns AS ic
                     WHERE ic.[object_id] = kc.[parent_object_id]
                         AND ic.[index_id] = kc.[unique_index_id]
                         AND ic.[key_ordinal] > 0) = 1
                AND EXISTS (SELECT 1 FROM sys.index_columns AS ic
                            INNER JOIN sys.columns AS c ON c.[object_id] = ic.[object_id] AND c.[column_id] = ic.[column_id]
                            WHERE ic.[object_id] = kc.[parent_object_id]
                                AND ic.[index_id] = kc.[unique_index_id]
                                AND ic.[key_ordinal] = 1 AND c.[name] = N'BookingId');

            IF @bookingPrimaryKey IS NULL
                THROW 50000, 'Expected booking.Bookings to have a primary key on BookingId.', 1;

            DECLARE @dropBookingPrimaryKey nvarchar(max) = N'ALTER TABLE [booking].[Bookings] DROP CONSTRAINT ' + QUOTENAME(@bookingPrimaryKey);
            EXEC sp_executesql @dropBookingPrimaryKey;
            """);

        string[] tables = ["ShowtimeSeatBookings", "ReservationSeats", "Reservations", "PaymentCapturedOutboxMessages", "CheckoutPayments", "CheckoutOutboxMessages", "Bookings"];
        foreach (var table in tables)
        {
            migrationBuilder.DropColumn("BookingId", table, "booking");
            migrationBuilder.AddColumn<Guid>("BookingId", table, schema: "booking", type: "uniqueidentifier", nullable: false);
        }

        migrationBuilder.AddPrimaryKey("PK_Bookings", "Bookings", "BookingId", "booking");
        migrationBuilder.AddPrimaryKey("PK_Reservations", "Reservations", "BookingId", "booking");
        migrationBuilder.AddPrimaryKey("PK_ReservationSeats", "ReservationSeats", new[] { "BookingId", "SeatId" }, "booking");
        migrationBuilder.AddPrimaryKey("PK_CheckoutPayments", "CheckoutPayments", "BookingId", "booking");
        migrationBuilder.AddPrimaryKey("PK_CheckoutOutboxMessages", "CheckoutOutboxMessages", "BookingId", "booking");
        migrationBuilder.CreateIndex("IX_SeatBookings_BookingId", "ShowtimeSeatBookings", "BookingId", "booking");
        migrationBuilder.CreateIndex("IX_PaymentCapturedOutboxMessages_BookingId", "PaymentCapturedOutboxMessages", "BookingId", "booking", unique: true);
        migrationBuilder.AddForeignKey("FK_SeatBookings_Bookings", "ShowtimeSeatBookings", "BookingId", "Bookings", "booking", "booking", "BookingId");
        migrationBuilder.AddForeignKey("FK_Reservations_Bookings_BookingId", "Reservations", "BookingId", "Bookings", "booking", "booking", "BookingId", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey("FK_ReservationSeats_Reservations_BookingId", "ReservationSeats", "BookingId", "Reservations", "booking", "booking", "BookingId", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey("FK_CheckoutPayments_Reservations_BookingId", "CheckoutPayments", "BookingId", "Reservations", "booking", "booking", "BookingId", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey("FK_CheckoutOutboxMessages_CheckoutPayments_BookingId", "CheckoutOutboxMessages", "BookingId", "CheckoutPayments", "booking", "booking", "BookingId", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey("FK_PaymentCapturedOutboxMessages_CheckoutPayments_BookingId", "PaymentCapturedOutboxMessages", "BookingId", "CheckoutPayments", "booking", "booking", "BookingId", onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        throw new NotSupportedException("Reverting GUID booking identifiers requires a separate data migration.");
}
