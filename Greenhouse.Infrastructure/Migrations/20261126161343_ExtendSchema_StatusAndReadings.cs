using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Greenhouse.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExtendSchema_StatusAndReadings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastTemperature",
                table: "Devices",
                newName: "Temperature");

            migrationBuilder.RenameColumn(
                name: "LastHumidity",
                table: "Devices",
                newName: "Humidity");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Devices",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdated",
                table: "Devices",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Devices",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "Offline");

            // переносимо старий стан IsEnabled у нову колонку Status, щоб не втратити дані
            migrationBuilder.Sql(
                "UPDATE \"Devices\" SET \"Status\" = CASE WHEN \"IsEnabled\" = 1 THEN 'Online' ELSE 'Offline' END, " +
                "\"LastUpdated\" = strftime('%Y-%m-%d %H:%M:%S', 'now');");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                table: "Devices");

            migrationBuilder.CreateTable(
                name: "SensorReadings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DeviceId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Temperature = table.Column<double>(type: "REAL", precision: 5, scale: 2, nullable: false),
                    Humidity = table.Column<double>(type: "REAL", precision: 5, scale: 2, nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SensorReadings", x => x.Id);
                    table.CheckConstraint("CK_Readings_Humidity", "\"Humidity\" BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_Readings_Temperature", "\"Temperature\" BETWEEN -50 AND 100");
                    table.ForeignKey(
                        name: "FK_SensorReadings_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Devices_Name",
                table: "Devices",
                column: "Name");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Devices_Humidity",
                table: "Devices",
                sql: "\"Humidity\" IS NULL OR (\"Humidity\" BETWEEN 0 AND 100)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Devices_Status",
                table: "Devices",
                sql: "\"Status\" IN ('Online','Offline','Maintenance')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Devices_Temperature",
                table: "Devices",
                sql: "\"Temperature\" IS NULL OR (\"Temperature\" BETWEEN -50 AND 100)");

            migrationBuilder.CreateIndex(
                name: "IX_SensorReadings_DeviceId_RecordedAt",
                table: "SensorReadings",
                columns: new[] { "DeviceId", "RecordedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SensorReadings");

            migrationBuilder.DropIndex(
                name: "IX_Devices_Name",
                table: "Devices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Devices_Humidity",
                table: "Devices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Devices_Status",
                table: "Devices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Devices_Temperature",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "LastUpdated",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Devices");

            migrationBuilder.RenameColumn(
                name: "Temperature",
                table: "Devices",
                newName: "LastTemperature");

            migrationBuilder.RenameColumn(
                name: "Humidity",
                table: "Devices",
                newName: "LastHumidity");

            migrationBuilder.AlterColumn<string>(
                name: "Location",
                table: "Devices",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldDefaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                table: "Devices",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
