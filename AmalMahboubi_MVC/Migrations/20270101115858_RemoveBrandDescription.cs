using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AmalMahboubi_MVC.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBrandDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Brands");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Brands",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
