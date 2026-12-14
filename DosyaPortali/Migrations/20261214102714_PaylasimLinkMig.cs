using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DosyaPortali.Migrations
{
    /// <inheritdoc />
    public partial class PaylasimLinkMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ShareExpires",
                table: "FileItems",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShareToken",
                table: "FileItems",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShareExpires",
                table: "FileItems");

            migrationBuilder.DropColumn(
                name: "ShareToken",
                table: "FileItems");
        }
    }
}
