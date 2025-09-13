using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoClaims.Migrations
{
    /// <inheritdoc />
    public partial class AddedAmountscheks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DamageExpense",
                table: "PolicyDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LiabilityExpense",
                table: "PolicyDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LossExpense",
                table: "PolicyDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DamageExpense",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "LiabilityExpense",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "LossExpense",
                table: "PolicyDetails");
        }
    }
}
