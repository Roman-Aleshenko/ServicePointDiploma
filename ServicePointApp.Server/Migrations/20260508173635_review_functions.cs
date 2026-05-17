using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServicePoint.Migrations
{
    /// <inheritdoc />
    public partial class review_functions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ReplyDate",
                table: "Reviews",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReplyText",
                table: "Reviews",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReplyDate",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "ReplyText",
                table: "Reviews");
        }
    }
}
