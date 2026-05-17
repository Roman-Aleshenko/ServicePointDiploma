using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServicePoint.Migrations
{
    /// <inheritdoc />
    public partial class newTablesUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "verificationcode",
                table: "UserAccount",
                newName: "VerificationCode");

            migrationBuilder.RenameColumn(
                name: "userrole",
                table: "UserAccount",
                newName: "UserRole");

            migrationBuilder.RenameColumn(
                name: "updatedAt",
                table: "UserAccount",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "password",
                table: "UserAccount",
                newName: "Password");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "UserAccount",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "isverified",
                table: "UserAccount",
                newName: "IsVerified");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "UserAccount",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "createdAt",
                table: "UserAccount",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "UserAccount",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "UserAccount",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "UserAccount",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bio",
                table: "UserAccount");

            migrationBuilder.DropColumn(
                name: "City",
                table: "UserAccount");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "UserAccount");

            migrationBuilder.RenameColumn(
                name: "VerificationCode",
                table: "UserAccount",
                newName: "verificationcode");

            migrationBuilder.RenameColumn(
                name: "UserRole",
                table: "UserAccount",
                newName: "userrole");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "UserAccount",
                newName: "updatedAt");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "UserAccount",
                newName: "password");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "UserAccount",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "IsVerified",
                table: "UserAccount",
                newName: "isverified");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "UserAccount",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "UserAccount",
                newName: "createdAt");
        }
    }
}
