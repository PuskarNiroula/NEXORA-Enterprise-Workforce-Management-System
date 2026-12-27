using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NEXORA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TeamLead : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_team_department_department_id",
                table: "team");

            migrationBuilder.AddColumn<string>(
                name: "team_lead",
                table: "team",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_team_department_department_id",
                table: "team",
                column: "department_id",
                principalTable: "department",
                principalColumn: "department_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_team_employees_department_id",
                table: "team",
                column: "department_id",
                principalTable: "employees",
                principalColumn: "employee_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_team_department_department_id",
                table: "team");

            migrationBuilder.DropForeignKey(
                name: "FK_team_employees_department_id",
                table: "team");

            migrationBuilder.DropColumn(
                name: "team_lead",
                table: "team");

            migrationBuilder.AddForeignKey(
                name: "FK_team_department_department_id",
                table: "team",
                column: "department_id",
                principalTable: "department",
                principalColumn: "department_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
