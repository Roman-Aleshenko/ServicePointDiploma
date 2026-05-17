using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ServicePoint.Migrations
{
    /// <inheritdoc />
    public partial class AddFavorites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Businesses_UserAccounts_OwnerUserId",
                table: "Businesses");

            migrationBuilder.RenameColumn(
                name: "OwnerUserId",
                table: "Businesses",
                newName: "OwnerPerformerId");

            migrationBuilder.RenameIndex(
                name: "IX_Businesses_OwnerUserId",
                table: "Businesses",
                newName: "IX_Businesses_OwnerPerformerId");

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ServiceId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_UserAccounts_UserId",
                        column: x => x.UserId,
                        principalTable: "UserAccounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_ServiceId",
                table: "Favorites",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId",
                table: "Favorites",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Businesses_UserAccounts_OwnerPerformerId",
                table: "Businesses",
                column: "OwnerPerformerId",
                principalTable: "UserAccounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Businesses_UserAccounts_OwnerPerformerId",
                table: "Businesses");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.RenameColumn(
                name: "OwnerPerformerId",
                table: "Businesses",
                newName: "OwnerUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Businesses_OwnerPerformerId",
                table: "Businesses",
                newName: "IX_Businesses_OwnerUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Businesses_UserAccounts_OwnerUserId",
                table: "Businesses",
                column: "OwnerUserId",
                principalTable: "UserAccounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
