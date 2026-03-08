using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manu_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddComputerComponentFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Brand",
                table: "ProductItems",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specifications",
                table: "ProductItems",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Supplier",
                table: "ProductItems",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Brand",
                table: "ProductItems");

            migrationBuilder.DropColumn(
                name: "Specifications",
                table: "ProductItems");

            migrationBuilder.DropColumn(
                name: "Supplier",
                table: "ProductItems");
        }
    }
}
