using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeePortal.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddYearToLeaveSummary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "EmployeeLeavesSummary",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Year",
                table: "EmployeeLeavesSummary");
        }
    }
}
