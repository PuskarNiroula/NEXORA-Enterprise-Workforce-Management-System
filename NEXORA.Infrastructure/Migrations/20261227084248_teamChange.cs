using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NEXORA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class teamChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_team_employees_department_id",
                table: "team");

            migrationBuilder.AlterColumn<Guid>(
                name: "team_lead",
                table: "team",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_team_team_lead",
                table: "team",
                column: "team_lead");

            migrationBuilder.AddForeignKey(
                name: "FK_team_employees_team_lead",
                table: "team",
                column: "team_lead",
                principalTable: "employees",
                principalColumn: "employee_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_team_employees_team_lead",
                table: "team");

            migrationBuilder.DropIndex(
                name: "IX_team_team_lead",
                table: "team");

            migrationBuilder.AlterColumn<string>(
                name: "team_lead",
                table: "team",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_team_employees_department_id",
                table: "team",
                column: "department_id",
                principalTable: "employees",
                principalColumn: "employee_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
