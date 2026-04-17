using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeePortal.Data.Migrations
{
    /// <inheritdoc />
    public partial class BonusUniquePerSalaryAndType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bonuses_SalaryId",
                table: "Bonuses");

            migrationBuilder.CreateIndex(
                name: "IX_Bonuses_SalaryId_BonusTypeId",
                table: "Bonuses",
                columns: new[] { "SalaryId", "BonusTypeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bonuses_SalaryId_BonusTypeId",
                table: "Bonuses");

            migrationBuilder.CreateIndex(
                name: "IX_Bonuses_SalaryId",
                table: "Bonuses",
                column: "SalaryId");
        }
    }
}
