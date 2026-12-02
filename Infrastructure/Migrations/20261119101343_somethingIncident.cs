using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class somethingIncident : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncidentAssignment_Incidents_IncidentId",
                table: "IncidentAssignment");

            migrationBuilder.DropIndex(
                name: "IX_IncidentAssignment_IncidentId",
                table: "IncidentAssignment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_IncidentAssignment_IncidentId",
                table: "IncidentAssignment",
                column: "IncidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentAssignment_Incidents_IncidentId",
                table: "IncidentAssignment",
                column: "IncidentId",
                principalTable: "Incidents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
