using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventBookingSystem.Core.Migrations
{
    /// <inheritdoc />
    public partial class PassFieldRefactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Day",
                table: "AddOns");

            migrationBuilder.DropColumn(
                name: "Day",
                table: "AccessPasses");

            migrationBuilder.RenameColumn(
                name: "basePrice",
                table: "AccessPasses",
                newName: "BasePrice");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "AddOns",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidFrom",
                table: "AccessPasses",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidUntil",
                table: "AccessPasses",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "AddOns");

            migrationBuilder.DropColumn(
                name: "ValidFrom",
                table: "AccessPasses");

            migrationBuilder.DropColumn(
                name: "ValidUntil",
                table: "AccessPasses");

            migrationBuilder.RenameColumn(
                name: "BasePrice",
                table: "AccessPasses",
                newName: "basePrice");

            migrationBuilder.AddColumn<int>(
                name: "Day",
                table: "AddOns",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day",
                table: "AccessPasses",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
