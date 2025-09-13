using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoClaims.Migrations
{
    /// <inheritdoc />
    public partial class back : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CondoFNOLs_PolicyDetails_PolicyId",
                table: "CondoFNOLs");

            migrationBuilder.DropIndex(
                name: "IX_CondoFNOLs_PolicyId",
                table: "CondoFNOLs");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CondoFNOLs_PolicyDetails_PolicyDetailsModelPolicyId",
                table: "CondoFNOLs");

            migrationBuilder.DropIndex(
                name: "IX_CondoFNOLs_PolicyDetailsModelPolicyId",
                table: "CondoFNOLs");

            migrationBuilder.DropColumn(
                name: "PolicyDetailsModelPolicyId",
                table: "CondoFNOLs");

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
    }
}
