using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class alert : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alerts_AlertEvaluationStates_AlertEvaluationStateId",
                table: "Alerts");

            migrationBuilder.AlterColumn<Guid>(
                name: "AlertEvaluationStateId",
                table: "Alerts",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "EvaluationStateId",
                table: "Alerts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddForeignKey(
                name: "FK_Alerts_AlertEvaluationStates_AlertEvaluationStateId",
                table: "Alerts",
                column: "AlertEvaluationStateId",
                principalTable: "AlertEvaluationStates",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alerts_AlertEvaluationStates_AlertEvaluationStateId",
                table: "Alerts");

            migrationBuilder.DropColumn(
                name: "EvaluationStateId",
                table: "Alerts");

            migrationBuilder.AlterColumn<Guid>(
                name: "AlertEvaluationStateId",
                table: "Alerts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Alerts_AlertEvaluationStates_AlertEvaluationStateId",
                table: "Alerts",
                column: "AlertEvaluationStateId",
                principalTable: "AlertEvaluationStates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
