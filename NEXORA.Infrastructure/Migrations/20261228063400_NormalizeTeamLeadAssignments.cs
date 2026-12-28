using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using NEXORA.Infrastructure.Data;

#nullable disable

namespace NEXORA.Infrastructure.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261228063400_NormalizeTeamLeadAssignments")]
public sealed class NormalizeTeamLeadAssignments : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE team
            SET team_lead = (
                SELECT TOP (1) team_members.member_id
                FROM team_members
                WHERE team_members.team_id = team.TeamId
                ORDER BY team_members.team_member_id
            )
            WHERE EXISTS (
                SELECT 1
                FROM team_members
                WHERE team_members.team_id = team.TeamId
            )
            AND NOT EXISTS (
                SELECT 1
                FROM team_members
                WHERE team_members.team_id = team.TeamId
                  AND team_members.member_id = team.team_lead
            );

            UPDATE team
            SET team_lead = NULL
            WHERE NOT EXISTS (
                SELECT 1
                FROM team_members
                WHERE team_members.team_id = team.TeamId
            )
            AND team_lead IS NOT NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
    }
}
