using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations.Monitoring
{
    /// <inheritdoc />
    public partial class FixedMonitoring : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MonitoringEventRecords",
                table: "MonitoringEventRecords");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "MonitoringEventRecords",
                newName: "Payload");

            migrationBuilder.RenameColumn(
                name: "EventId",
                table: "MonitoringEventRecords",
                newName: "ExternalEventId");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "MonitoringEventRecords",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_MonitoringEventRecords",
                table: "MonitoringEventRecords",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MonitoringEventRecords",
                table: "MonitoringEventRecords");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "MonitoringEventRecords");

            migrationBuilder.RenameColumn(
                name: "Payload",
                table: "MonitoringEventRecords",
                newName: "Data");

            migrationBuilder.RenameColumn(
                name: "ExternalEventId",
                table: "MonitoringEventRecords",
                newName: "EventId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MonitoringEventRecords",
                table: "MonitoringEventRecords",
                column: "EventId");
        }
    }
}
