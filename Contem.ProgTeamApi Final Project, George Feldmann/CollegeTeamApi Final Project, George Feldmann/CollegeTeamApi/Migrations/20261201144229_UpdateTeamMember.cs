using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollegeTeamApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTeamMember : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "TeamMembers",
                keyColumn: "TeamMemberId",
                keyValue: 1,
                columns: new[] { "Birthdate", "FullName", "YearInProgram" },
                values: new object[] { new DateTime(1999, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "George Feldmann", "Senior" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "TeamMembers",
                keyColumn: "TeamMemberId",
                keyValue: 1,
                columns: new[] { "Birthdate", "FullName", "YearInProgram" },
                values: new object[] { new DateTime(2005, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jordan Ellis", "Junior" });
        }
    }
}
