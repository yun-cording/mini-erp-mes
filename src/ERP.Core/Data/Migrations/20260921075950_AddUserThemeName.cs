using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Core.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserThemeName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ThemeName",
                table: "AspNetUsers",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThemeName",
                table: "AspNetUsers");
        }
    }
}
