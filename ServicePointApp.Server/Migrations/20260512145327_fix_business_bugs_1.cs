using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServicePoint.Migrations
{
    /// <inheritdoc />
    public partial class fix_business_bugs_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Businesses_UserAccounts_OwnerId",
                table: "Businesses");

            migrationBuilder.DropIndex(
                name: "IX_Businesses_OwnerId",
                table: "Businesses");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Businesses");

            migrationBuilder.CreateIndex(
                name: "IX_Businesses_OwnerUserId",
                table: "Businesses",
                column: "OwnerUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Businesses_UserAccounts_OwnerUserId",
                table: "Businesses",
                column: "OwnerUserId",
                principalTable: "UserAccounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Businesses_UserAccounts_OwnerUserId",
                table: "Businesses");

            migrationBuilder.DropIndex(
                name: "IX_Businesses_OwnerUserId",
                table: "Businesses");

            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "Businesses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Businesses_OwnerId",
                table: "Businesses",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Businesses_UserAccounts_OwnerId",
                table: "Businesses",
                column: "OwnerId",
                principalTable: "UserAccounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
