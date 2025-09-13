using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoClaims.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PolicyDetails",
                columns: table => new
                {
                    PolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CoverageLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpenseReserve = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Deductible = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdditionalLivingExpenseTaken = table.Column<bool>(type: "bit", nullable: false),
                    IsPersonalBelongingsOrStructuralDamageTaken = table.Column<bool>(type: "bit", nullable: false),
                    IsPersonalLiabilityTaken = table.Column<bool>(type: "bit", nullable: false),
                    AdditionalLivingExpenseLossCategory = table.Column<int>(type: "int", nullable: false),
                    PersonalBelongingsOrStructuralDamageLossCategory = table.Column<int>(type: "int", nullable: false),
                    PersonalLiabilityLossCategory = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicyDetails", x => x.PolicyId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "CondoFNOLs",
                columns: table => new
                {
                    ClaimId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InsuredName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LossDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ApartmentUnit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UploadPhotos = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadDocuments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CoverageLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LossLocationAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    WitnessName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WitnessContact = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WitnessAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserClaimAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ClaimAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsAdditionalLivingExpenseTaken = table.Column<bool>(type: "bit", nullable: false),
                    ClaimStatus = table.Column<int>(type: "int", nullable: false),
                    IsPersonalBelongingsOrStructuralDamageTaken = table.Column<bool>(type: "bit", nullable: false),
                    IsPersonalLiabilityTaken = table.Column<bool>(type: "bit", nullable: false),
                    PolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PolicyDetailsModelPolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserModelUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CondoFNOLs", x => x.ClaimId);
                    table.ForeignKey(
                        name: "FK_CondoFNOLs_PolicyDetails_PolicyDetailsModelPolicyId",
                        column: x => x.PolicyDetailsModelPolicyId,
                        principalTable: "PolicyDetails",
                        principalColumn: "PolicyId");
                    table.ForeignKey(
                        name: "FK_CondoFNOLs_Users_UserModelUserId",
                        column: x => x.UserModelUserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CondoFNOLs_PolicyDetailsModelPolicyId",
                table: "CondoFNOLs",
                column: "PolicyDetailsModelPolicyId");

            migrationBuilder.CreateIndex(
                name: "IX_CondoFNOLs_UserModelUserId",
                table: "CondoFNOLs",
                column: "UserModelUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CondoFNOLs");

            migrationBuilder.DropTable(
                name: "PolicyDetails");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
