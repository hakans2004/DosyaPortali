using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DosyaPortali.Migrations
{
    /// <inheritdoc />
    public partial class GorunurlukMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "FileItems",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "FileItems");
        }
    }
}
