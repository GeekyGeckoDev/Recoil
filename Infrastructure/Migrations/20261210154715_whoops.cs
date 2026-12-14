using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class whoops : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alerts_IncidentAssignments_AssignmentId",
                table: "Alerts");

            migrationBuilder.DropIndex(
                name: "IX_Alerts_AssignmentId",
                table: "Alerts");

            migrationBuilder.DropColumn(
                name: "AssignmentId",
                table: "Alerts");

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "ApplicationLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraceId",
                table: "Alerts",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "ApplicationLogs");

            migrationBuilder.DropColumn(
                name: "TraceId",
                table: "Alerts");

            migrationBuilder.AddColumn<Guid>(
                name: "AssignmentId",
                table: "Alerts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_AssignmentId",
                table: "Alerts",
                column: "AssignmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Alerts_IncidentAssignments_AssignmentId",
                table: "Alerts",
                column: "AssignmentId",
                principalTable: "IncidentAssignments",
                principalColumn: "Id");
        }
    }
}
