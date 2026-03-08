using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manu_Track.Migrations
{
    /// <inheritdoc />
    public partial class Phase1ManufacturingEnhancements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add columns to ProductOrders
            migrationBuilder.AddColumn<string>(
                name: "CurrentStatus",
                table: "ProductOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                defaultValue: "Design");

            migrationBuilder.AddColumn<int>(
                name: "OverallProgress",
                table: "ProductOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "EstimatedCompletionDate",
                table: "ProductOrders",
                type: "datetime2",
                nullable: true);

            // Create BillOfMaterials table
            migrationBuilder.CreateTable(
                name: "BillOfMaterials",
                columns: table => new
                {
                    BOM_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductItem_Id = table.Column<int>(type: "int", nullable: false),
                    RawMaterial_Id = table.Column<int>(type: "int", nullable: false),
                    QuantityRequired = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillOfMaterials", x => x.BOM_Id);
                    table.ForeignKey(
                        name: "FK_BillOfMaterials_ProductItems_ProductItem_Id",
                        column: x => x.ProductItem_Id,
                        principalTable: "ProductItems",
                        principalColumn: "ProductItem_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterials_ProductItems_RawMaterial_Id",
                        column: x => x.RawMaterial_Id,
                        principalTable: "ProductItems",
                        principalColumn: "ProductItem_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            // Create ProductionStatuses table
            migrationBuilder.CreateTable(
                name: "ProductionStatuses",
                columns: table => new
                {
                    ProductionStatus_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrder_Id = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProgressPercentage = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TransitionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpectedCompletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualCompletionDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionStatuses", x => x.ProductionStatus_Id);
                    table.ForeignKey(
                        name: "FK_ProductionStatuses_ProductOrders_ProductOrder_Id",
                        column: x => x.ProductOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Create MaterialConsumptions table
            migrationBuilder.CreateTable(
                name: "MaterialConsumptions",
                columns: table => new
                {
                    MaterialConsumption_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrder_Id = table.Column<int>(type: "int", nullable: false),
                    Inventory_Id = table.Column<int>(type: "int", nullable: false),
                    QuantityConsumed = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    ConsumptionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialConsumptions", x => x.MaterialConsumption_Id);
                    table.ForeignKey(
                        name: "FK_MaterialConsumptions_Inventories_Inventory_Id",
                        column: x => x.Inventory_Id,
                        principalTable: "Inventories",
                        principalColumn: "Inventory_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialConsumptions_ProductOrders_ProductOrder_Id",
                        column: x => x.ProductOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // Create indexes
            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterials_ProductItem_Id",
                table: "BillOfMaterials",
                column: "ProductItem_Id");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterials_RawMaterial_Id",
                table: "BillOfMaterials",
                column: "RawMaterial_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialConsumptions_Inventory_Id",
                table: "MaterialConsumptions",
                column: "Inventory_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialConsumptions_ProductOrder_Id",
                table: "MaterialConsumptions",
                column: "ProductOrder_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionStatuses_ProductOrder_Id",
                table: "ProductionStatuses",
                column: "ProductOrder_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialConsumptions");

            migrationBuilder.DropTable(
                name: "BillOfMaterials");

            migrationBuilder.DropTable(
                name: "ProductionStatuses");

            migrationBuilder.DropColumn(
                name: "CurrentStatus",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "OverallProgress",
                table: "ProductOrders");

            migrationBuilder.DropColumn(
                name: "EstimatedCompletionDate",
                table: "ProductOrders");
        }
    }
}
