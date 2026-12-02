using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class nullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alerts_IncidentAssignments_AssignmentId",
                table: "Alerts");

            migrationBuilder.AlterColumn<Guid>(
                name: "AssignmentId",
                table: "Alerts",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Alerts_IncidentAssignments_AssignmentId",
                table: "Alerts",
                column: "AssignmentId",
                principalTable: "IncidentAssignments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alerts_IncidentAssignments_AssignmentId",
                table: "Alerts");

            migrationBuilder.AlterColumn<Guid>(
                name: "AssignmentId",
                table: "Alerts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Alerts_IncidentAssignments_AssignmentId",
                table: "Alerts",
                column: "AssignmentId",
                principalTable: "IncidentAssignments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
