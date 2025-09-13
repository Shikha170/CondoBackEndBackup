using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoClaims.Migrations
{
    /// <inheritdoc />
    public partial class AddedAmounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsBodilyInjuryCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsElectronicsCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFurnitureCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLegalDefenseCostsCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMealsCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPropertyDamageToOthersCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRoofCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsTemporaryHousingCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsTransportationCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWallsCovered",
                table: "PolicyDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "DamageExpense",
                table: "CondoFNOLs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LiabilityExpense",
                table: "CondoFNOLs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LossExpense",
                table: "CondoFNOLs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsBodilyInjuryCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "IsElectronicsCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "IsFurnitureCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "IsLegalDefenseCostsCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "IsMealsCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "IsPropertyDamageToOthersCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "IsRoofCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "IsTemporaryHousingCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "IsTransportationCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "IsWallsCovered",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "DamageExpense",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "LiabilityExpense",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "LossExpense",
                table: "CondoFNOLs");
        }
    }
}
