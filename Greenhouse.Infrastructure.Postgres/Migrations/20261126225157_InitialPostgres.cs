using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Greenhouse.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "greenhouse");

            migrationBuilder.CreateTable(
                name: "Devices",
                schema: "greenhouse",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Location = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: ""),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "Offline"),
                    Temperature = table.Column<double>(type: "double precision", precision: 5, scale: 2, nullable: true),
                    Humidity = table.Column<double>(type: "double precision", precision: 5, scale: 2, nullable: true),
                    LastReadingAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices", x => x.Id);
                    table.CheckConstraint("CK_Devices_Humidity", "\"Humidity\" IS NULL OR (\"Humidity\" BETWEEN 0 AND 100)");
                    table.CheckConstraint("CK_Devices_Status", "\"Status\" IN ('Online','Offline','Maintenance')");
                    table.CheckConstraint("CK_Devices_Temperature", "\"Temperature\" IS NULL OR (\"Temperature\" BETWEEN -50 AND 100)");
                });

            migrationBuilder.CreateTable(
                name: "SensorReadings",
                schema: "greenhouse",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                    Temperature = table.Column<double>(type: "double precision", precision: 5, scale: 2, nullable: false),
                    Humidity = table.Column<double>(type: "double precision", precision: 5, scale: 2, nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SensorReadings", x => x.Id);
                    table.CheckConstraint("CK_Readings_Humidity", "\"Humidity\" BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_Readings_Temperature", "\"Temperature\" BETWEEN -50 AND 100");
                    table.ForeignKey(
                        name: "FK_SensorReadings_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalSchema: "greenhouse",
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Devices_Name",
                schema: "greenhouse",
                table: "Devices",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_SensorReadings_DeviceId_RecordedAt",
                schema: "greenhouse",
                table: "SensorReadings",
                columns: new[] { "DeviceId", "RecordedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SensorReadings",
                schema: "greenhouse");

            migrationBuilder.DropTable(
                name: "Devices",
                schema: "greenhouse");
        }
    }
}
