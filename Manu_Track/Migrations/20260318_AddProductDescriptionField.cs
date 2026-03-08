using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manu_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddProductDescriptionField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ProductItems",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "ProductItems");
        }
    }
}
