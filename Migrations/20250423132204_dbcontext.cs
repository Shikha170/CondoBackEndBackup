using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CondoClaims.Migrations
{
    /// <inheritdoc />
    public partial class dbcontext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notification_CondoFNOLs_CondoFNOLModelClaimId",
                table: "Notification");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Notification",
                table: "Notification");

            migrationBuilder.RenameTable(
                name: "Notification",
                newName: "Notifications");

            migrationBuilder.RenameIndex(
                name: "IX_Notification_CondoFNOLModelClaimId",
                table: "Notifications",
                newName: "IX_Notifications_CondoFNOLModelClaimId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Notifications",
                table: "Notifications",
                column: "NotificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_CondoFNOLs_CondoFNOLModelClaimId",
                table: "Notifications",
                column: "CondoFNOLModelClaimId",
                principalTable: "CondoFNOLs",
                principalColumn: "ClaimId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_CondoFNOLs_CondoFNOLModelClaimId",
                table: "Notifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Notifications",
                table: "Notifications");

            migrationBuilder.RenameTable(
                name: "Notifications",
                newName: "Notification");

            migrationBuilder.RenameIndex(
                name: "IX_Notifications_CondoFNOLModelClaimId",
                table: "Notification",
                newName: "IX_Notification_CondoFNOLModelClaimId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Notification",
                table: "Notification",
                column: "NotificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notification_CondoFNOLs_CondoFNOLModelClaimId",
                table: "Notification",
                column: "CondoFNOLModelClaimId",
                principalTable: "CondoFNOLs",
                principalColumn: "ClaimId");
        }
    }
}
