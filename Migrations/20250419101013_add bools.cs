using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoClaims.Migrations
{
    /// <inheritdoc />
    public partial class addbools : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalLivingExpenseLossCategory",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "PersonalBelongingsOrStructuralDamageLossCategory",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "PersonalLiabilityLossCategory",
                table: "CondoFNOLs");

            migrationBuilder.AddColumn<bool>(
                name: "IsBodilyInjuryCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsElectronicsCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFurnitureCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLegalDefenseCostsCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMealsCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPropertyDamageToOthersCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRoofCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsTemporaryHousingCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsTransportationCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWallsCovered",
                table: "CondoFNOLs",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsBodilyInjuryCovered",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "IsElectronicsCovered",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "IsFurnitureCovered",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "IsLegalDefenseCostsCovered",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "IsMealsCovered",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "IsPropertyDamageToOthersCovered",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "IsRoofCovered",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "IsTemporaryHousingCovered",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "IsTransportationCovered",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "IsWallsCovered",
                table: "CondoFNOLs");

            migrationBuilder.AddColumn<int>(
                name: "AdditionalLivingExpenseLossCategory",
                table: "CondoFNOLs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PersonalBelongingsOrStructuralDamageLossCategory",
                table: "CondoFNOLs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PersonalLiabilityLossCategory",
                table: "CondoFNOLs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
