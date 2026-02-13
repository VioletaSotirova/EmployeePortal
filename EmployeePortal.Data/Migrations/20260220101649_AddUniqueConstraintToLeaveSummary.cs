using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeePortal.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueConstraintToLeaveSummary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeLeavesSummary_ApplicationUserId",
                table: "EmployeeLeavesSummary");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLeavesSummary_ApplicationUserId_LeaveTypeId_Year",
                table: "EmployeeLeavesSummary",
                columns: new[] { "ApplicationUserId", "LeaveTypeId", "Year" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeLeavesSummary_ApplicationUserId_LeaveTypeId_Year",
                table: "EmployeeLeavesSummary");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeLeavesSummary_ApplicationUserId",
                table: "EmployeeLeavesSummary",
                column: "ApplicationUserId");
        }
    }
}
