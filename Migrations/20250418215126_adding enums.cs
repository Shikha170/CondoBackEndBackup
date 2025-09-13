using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoClaims.Migrations
{
    /// <inheritdoc />
    public partial class addingenums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CondoFNOLs_PolicyDetails_PolicyDetailsModelPolicyId",
                table: "CondoFNOLs");

            migrationBuilder.DropIndex(
                name: "IX_CondoFNOLs_PolicyDetailsModelPolicyId",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "AdditionalLivingExpenseLossCategory",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "PersonalBelongingsOrStructuralDamageLossCategory",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "PersonalLiabilityLossCategory",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "CoverageLimit",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "PolicyDetailsModelPolicyId",
                table: "CondoFNOLs");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "CondoFNOLs",
                newName: "FilingDate");

            migrationBuilder.AddColumn<string>(
                name: "ApartmentUnit",
                table: "PolicyDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "LossDescription",
                table: "CondoFNOLs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "ApartmentUnit",
                table: "CondoFNOLs",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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

            migrationBuilder.CreateIndex(
                name: "IX_CondoFNOLs_PolicyId",
                table: "CondoFNOLs",
                column: "PolicyId");

            migrationBuilder.AddForeignKey(
                name: "FK_CondoFNOLs_PolicyDetails_PolicyId",
                table: "CondoFNOLs",
                column: "PolicyId",
                principalTable: "PolicyDetails",
                principalColumn: "PolicyId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CondoFNOLs_PolicyDetails_PolicyId",
                table: "CondoFNOLs");

            migrationBuilder.DropIndex(
                name: "IX_CondoFNOLs_PolicyId",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "ApartmentUnit",
                table: "PolicyDetails");

            migrationBuilder.DropColumn(
                name: "AdditionalLivingExpenseLossCategory",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "PersonalBelongingsOrStructuralDamageLossCategory",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "PersonalLiabilityLossCategory",
                table: "CondoFNOLs");

            migrationBuilder.RenameColumn(
                name: "FilingDate",
                table: "CondoFNOLs",
                newName: "DateOfBirth");

            migrationBuilder.AddColumn<int>(
                name: "AdditionalLivingExpenseLossCategory",
                table: "PolicyDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PersonalBelongingsOrStructuralDamageLossCategory",
                table: "PolicyDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PersonalLiabilityLossCategory",
                table: "PolicyDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "LossDescription",
                table: "CondoFNOLs",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ApartmentUnit",
                table: "CondoFNOLs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "CondoFNOLs",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "CoverageLimit",
                table: "CondoFNOLs",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "PolicyDetailsModelPolicyId",
                table: "CondoFNOLs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CondoFNOLs_PolicyDetailsModelPolicyId",
                table: "CondoFNOLs",
                column: "PolicyDetailsModelPolicyId");

            migrationBuilder.AddForeignKey(
                name: "FK_CondoFNOLs_PolicyDetails_PolicyDetailsModelPolicyId",
                table: "CondoFNOLs",
                column: "PolicyDetailsModelPolicyId",
                principalTable: "PolicyDetails",
                principalColumn: "PolicyId");
        }
    }
}
