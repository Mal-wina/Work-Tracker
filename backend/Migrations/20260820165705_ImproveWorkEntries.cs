using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class ImproveWorkEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "WorkDate",
                table: "WorkEntries");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "WorkEntries",
                newName: "UpdatedAtUtc");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAtUtc",
                table: "WorkEntries",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EndedAtUtc",
                table: "WorkEntries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                table: "WorkEntries",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationName",
                table: "WorkEntries",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                table: "WorkEntries",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "StartedAtUtc",
                table: "WorkEntries",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "EndedAtUtc",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "LocationName",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "WorkEntries");

            migrationBuilder.DropColumn(
                name: "StartedAtUtc",
                table: "WorkEntries");

            migrationBuilder.RenameColumn(
                name: "UpdatedAtUtc",
                table: "WorkEntries",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<TimeOnly>(
                name: "EndTime",
                table: "WorkEntries",
                type: "time without time zone",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "StartTime",
                table: "WorkEntries",
                type: "time without time zone",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddColumn<DateOnly>(
                name: "WorkDate",
                table: "WorkEntries",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }
    }
}
