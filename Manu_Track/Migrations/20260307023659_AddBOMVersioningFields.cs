using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manu_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddBOMVersioningFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ActualQuantity",
                table: "ProductOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FeasibilityCheckDate",
                table: "ProductOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeasibilityNotes",
                table: "ProductOrders",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "MaterialsFeasible",
                table: "ProductOrders",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "ProductOrders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ScrapQuantity",
                table: "ProductOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "YieldPercentage",
                table: "ProductOrders",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "BillOfMaterials",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "BillOfMaterials",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "BillOfMaterials",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveDate",
                table: "BillOfMaterials",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiryDate",
                table: "BillOfMaterials",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "BillOfMaterials",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "BillOfMaterials",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Version",
                table: "BillOfMaterials",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "MaterialWastes",
                columns: table => new
                {
                    Waste_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrder_Id = table.Column<int>(type: "int", nullable: false),
                    Inventory_Id = table.Column<int>(type: "int", nullable: false),
                    QuantityWasted = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    WasteReason = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    WasteCategory = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WasteDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WastedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialWastes", x => x.Waste_Id);
                    table.ForeignKey(
                        name: "FK_MaterialWastes_Inventories_Inventory_Id",
                        column: x => x.Inventory_Id,
                        principalTable: "Inventories",
                        principalColumn: "Inventory_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialWastes_ProductOrders_ProductOrder_Id",
                        column: x => x.ProductOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductionAlerts",
                columns: table => new
                {
                    Alert_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AcknowledgedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcknowledgedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Resolution = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionAlerts", x => x.Alert_Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialWastes_Inventory_Id",
                table: "MaterialWastes",
                column: "Inventory_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialWastes_ProductOrder_Id",
                table: "MaterialWastes",
                column: "ProductOrder_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialWastes");

            migrationBuilder.DropTable(
                name: "ProductionAlerts");

            migrationBuilder.DropColumn(
                name: "ActualQuantity",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "FeasibilityCheckDate",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "FeasibilityNotes",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "MaterialsFeasible",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "ScrapQuantity",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "YieldPercentage",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "BillOfMaterials");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "BillOfMaterials");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "BillOfMaterials");

            migrationBuilder.DropColumn(
                name: "EffectiveDate",
                table: "BillOfMaterials");

            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "BillOfMaterials");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "BillOfMaterials");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "BillOfMaterials");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "BillOfMaterials");
        }
    }
}
