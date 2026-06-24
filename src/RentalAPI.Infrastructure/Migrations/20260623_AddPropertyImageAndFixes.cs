using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentalAPI.Infrastructure.Migrations
{
    public partial class AddPropertyImageAndFixes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Properties",
                type: "text",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "ImageUrl", table: "Properties");
        }
    }
}
