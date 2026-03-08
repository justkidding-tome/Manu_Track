using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manu_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddQuickWinsEnhancements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add new fields to ProductOrders table
            migrationBuilder.AddColumn<string>(
                name: "Priority",
                table: "ProductOrders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                defaultValue: "Medium");

            migrationBuilder.AddColumn<bool>(
                name: "MaterialsFeasible",
                table: "ProductOrders",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeasibilityNotes",
                table: "ProductOrders",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FeasibilityCheckDate",
                table: "ProductOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ActualQuantity",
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

            migrationBuilder.AddColumn<int>(
                name: "ScrapQuantity",
                table: "ProductOrders",
                type: "int",
                nullable: true);

            // Create MaterialWastes table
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
                    WasteCategory = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    WasteDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WastedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialWastes", x => x.Waste_Id);
                    table.ForeignKey(
                        name: "FK_MaterialWastes_ProductOrders_ProductOrder_Id",
                        column: x => x.ProductOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialWastes_Inventories_Inventory_Id",
                        column: x => x.Inventory_Id,
                        principalTable: "Inventories",
                        principalColumn: "Inventory_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            // Create ProductionAlerts table
            migrationBuilder.CreateTable(
                name: "ProductionAlerts",
                columns: table => new
                {
                    Alert_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AcknowledgedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcknowledgedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Resolution = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionAlerts", x => x.Alert_Id);
                });

            // Create indexes for better query performance
            migrationBuilder.CreateIndex(
                name: "IX_MaterialWastes_ProductOrder_Id",
                table: "MaterialWastes",
                column: "ProductOrder_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialWastes_Inventory_Id",
                table: "MaterialWastes",
                column: "Inventory_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialWastes_WasteDate",
                table: "MaterialWastes",
                column: "WasteDate");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionAlerts_IsActive",
                table: "ProductionAlerts",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionAlerts_Priority",
                table: "ProductionAlerts",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionAlerts_CreatedAt",
                table: "ProductionAlerts",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOrders_Priority",
                table: "ProductOrders",
                column: "Priority");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop indexes
            migrationBuilder.DropIndex(
                name: "IX_MaterialWastes_ProductOrder_Id",
                table: "MaterialWastes");

            migrationBuilder.DropIndex(
                name: "IX_MaterialWastes_Inventory_Id",
                table: "MaterialWastes");

            migrationBuilder.DropIndex(
                name: "IX_MaterialWastes_WasteDate",
                table: "MaterialWastes");

            migrationBuilder.DropIndex(
                name: "IX_ProductionAlerts_IsActive",
                table: "ProductionAlerts");

            migrationBuilder.DropIndex(
                name: "IX_ProductionAlerts_Priority",
                table: "ProductionAlerts");

            migrationBuilder.DropIndex(
                name: "IX_ProductionAlerts_CreatedAt",
                table: "ProductionAlerts");

            migrationBuilder.DropIndex(
                name: "IX_ProductOrders_Priority",
                table: "ProductOrders");

            // Drop tables
            migrationBuilder.DropTable(
                name: "MaterialWastes");

            migrationBuilder.DropTable(
                name: "ProductionAlerts");

            // Drop columns from ProductOrders
            migrationBuilder.DropColumn(
                name: "Priority",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "MaterialsFeasible",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "FeasibilityNotes",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "FeasibilityCheckDate",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "ActualQuantity",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "YieldPercentage",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "ScrapQuantity",
                table: "ProductOrders");
        }
    }
}
