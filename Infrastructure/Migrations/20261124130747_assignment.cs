using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class assignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_IncidentAssignments_IncidentId",
                table: "IncidentAssignments",
                column: "IncidentId");

            migrationBuilder.AddForeignKey(
                name: "FK_IncidentAssignments_Incidents_IncidentId",
                table: "IncidentAssignments",
                column: "IncidentId",
                principalTable: "Incidents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IncidentAssignments_Incidents_IncidentId",
                table: "IncidentAssignments");

            migrationBuilder.DropIndex(
                name: "IX_IncidentAssignments_IncidentId",
                table: "IncidentAssignments");
        }
    }
}
