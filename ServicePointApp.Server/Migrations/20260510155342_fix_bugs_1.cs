using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServicePoint.Migrations
{
    /// <inheritdoc />
    public partial class fix_bugs_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BusinessAddressText",
                table: "Performers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "BusinessLatitude",
                table: "Performers",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "BusinessLongitude",
                table: "Performers",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BusinessAddressText",
                table: "Performers");

            migrationBuilder.DropColumn(
                name: "BusinessLatitude",
                table: "Performers");

            migrationBuilder.DropColumn(
                name: "BusinessLongitude",
                table: "Performers");
        }
    }
}
