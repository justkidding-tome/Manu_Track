using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manu_Track.Migrations
{
    /// <inheritdoc />
    public partial class AddProductOrderStatusWorkflowFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CurrentStatus",
                table: "ProductOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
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

            migrationBuilder.CreateTable(
                name: "BillOfMaterials",
                columns: table => new
                {
                    BOM_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductItem_Id = table.Column<int>(type: "int", nullable: false),
                    RawMaterial_Id = table.Column<int>(type: "int", nullable: false),
                    QuantityRequired = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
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

            migrationBuilder.CreateTable(
                name: "MaterialConsumptions",
                columns: table => new
                {
                    MaterialConsumption_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrder_Id = table.Column<int>(type: "int", nullable: false),
                    Inventory_Id = table.Column<int>(type: "int", nullable: false),
                    QuantityConsumed = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ConsumptionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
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

            migrationBuilder.CreateTable(
                name: "ProductionCostTrackings",
                columns: table => new
                {
                    CostTracking_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdOrder_Id = table.Column<int>(type: "int", nullable: false),
                    MaterialCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LaborCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OverheadCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalActualCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BudgetedCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostVariancePercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LaborHours = table.Column<int>(type: "int", nullable: false),
                    LaborRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionCostTrackings", x => x.CostTracking_Id);
                    table.ForeignKey(
                        name: "FK_ProductionCostTrackings_ProductOrders_ProdOrder_Id",
                        column: x => x.ProdOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductionStageTransitions",
                columns: table => new
                {
                    Transition_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdOrder_Id = table.Column<int>(type: "int", nullable: false),
                    FromStage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ToStage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TransitionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    TransitionedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionStageTransitions", x => x.Transition_Id);
                    table.ForeignKey(
                        name: "FK_ProductionStageTransitions_ProductOrders_ProdOrder_Id",
                        column: x => x.ProdOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductionStatuses",
                columns: table => new
                {
                    ProductionStatus_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrder_Id = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProgressPercentage = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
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

            migrationBuilder.CreateTable(
                name: "ProductionTimeTrackings",
                columns: table => new
                {
                    TimeTracking_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdOrder_Id = table.Column<int>(type: "int", nullable: false),
                    Stage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EstimatedStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstimatedEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EstimatedHours = table.Column<int>(type: "int", nullable: false),
                    ActualHours = table.Column<int>(type: "int", nullable: false),
                    VariancePercentage = table.Column<int>(type: "int", nullable: false),
                    DelayReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionTimeTrackings", x => x.TimeTracking_Id);
                    table.ForeignKey(
                        name: "FK_ProductionTimeTrackings_ProductOrders_ProdOrder_Id",
                        column: x => x.ProdOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QCInspectionPoints",
                columns: table => new
                {
                    InspectionPoint_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InspectionPointName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Stage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AcceptanceCriteria = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QCInspectionPoints", x => x.InspectionPoint_Id);
                });

            migrationBuilder.CreateTable(
                name: "QualityControls",
                columns: table => new
                {
                    QC_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdOrder_Id = table.Column<int>(type: "int", nullable: false),
                    InspectionType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    InspectionStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InspectionNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    PassedQC = table.Column<bool>(type: "bit", nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DefectPercentage = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityControls", x => x.QC_Id);
                    table.ForeignKey(
                        name: "FK_QualityControls_ProductOrders_ProdOrder_Id",
                        column: x => x.ProdOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkInProgress",
                columns: table => new
                {
                    WIP_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdOrder_Id = table.Column<int>(type: "int", nullable: false),
                    QuantityInProgress = table.Column<int>(type: "int", nullable: false),
                    CurrentStage = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CompletionPercentage = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    StartedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpectedCompletionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkInProgress", x => x.WIP_Id);
                    table.ForeignKey(
                        name: "FK_WorkInProgress_ProductOrders_ProdOrder_Id",
                        column: x => x.ProdOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MaterialShortageAlerts",
                columns: table => new
                {
                    Alert_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdOrder_Id = table.Column<int>(type: "int", nullable: false),
                    BOM_Id = table.Column<int>(type: "int", nullable: false),
                    MaterialName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RequiredQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AvailableQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ShortageQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AlertStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ResolutionNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    AlertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsUrgent = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialShortageAlerts", x => x.Alert_Id);
                    table.ForeignKey(
                        name: "FK_MaterialShortageAlerts_BillOfMaterials_BOM_Id",
                        column: x => x.BOM_Id,
                        principalTable: "BillOfMaterials",
                        principalColumn: "BOM_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialShortageAlerts_ProductOrders_ProdOrder_Id",
                        column: x => x.ProdOrder_Id,
                        principalTable: "ProductOrders",
                        principalColumn: "ProdOrder_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductDefects",
                columns: table => new
                {
                    Defect_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QC_Id = table.Column<int>(type: "int", nullable: false),
                    DefectDescription = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DefectCategory = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DefectStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ResolutionNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DefectQuantity = table.Column<int>(type: "int", nullable: false),
                    IdentifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReportedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductDefects", x => x.Defect_Id);
                    table.ForeignKey(
                        name: "FK_ProductDefects_QualityControls_QC_Id",
                        column: x => x.QC_Id,
                        principalTable: "QualityControls",
                        principalColumn: "QC_Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                name: "IX_MaterialShortageAlerts_BOM_Id",
                table: "MaterialShortageAlerts",
                column: "BOM_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialShortageAlerts_ProdOrder_Id",
                table: "MaterialShortageAlerts",
                column: "ProdOrder_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductDefects_QC_Id",
                table: "ProductDefects",
                column: "QC_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionCostTrackings_ProdOrder_Id",
                table: "ProductionCostTrackings",
                column: "ProdOrder_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionStageTransitions_ProdOrder_Id",
                table: "ProductionStageTransitions",
                column: "ProdOrder_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionStatuses_ProductOrder_Id",
                table: "ProductionStatuses",
                column: "ProductOrder_Id");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionTimeTrackings_ProdOrder_Id",
                table: "ProductionTimeTrackings",
                column: "ProdOrder_Id");

            migrationBuilder.CreateIndex(
                name: "IX_QualityControls_ProdOrder_Id",
                table: "QualityControls",
                column: "ProdOrder_Id");

            migrationBuilder.CreateIndex(
                name: "IX_WorkInProgress_ProdOrder_Id",
                table: "WorkInProgress",
                column: "ProdOrder_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialConsumptions");

            migrationBuilder.DropTable(
                name: "MaterialShortageAlerts");

            migrationBuilder.DropTable(
                name: "ProductDefects");

            migrationBuilder.DropTable(
                name: "ProductionCostTrackings");

            migrationBuilder.DropTable(
                name: "ProductionStageTransitions");

            migrationBuilder.DropTable(
                name: "ProductionStatuses");

            migrationBuilder.DropTable(
                name: "ProductionTimeTrackings");

            migrationBuilder.DropTable(
                name: "QCInspectionPoints");

            migrationBuilder.DropTable(
                name: "WorkInProgress");

            migrationBuilder.DropTable(
                name: "BillOfMaterials");

            migrationBuilder.DropTable(
                name: "QualityControls");

            migrationBuilder.AlterColumn<string>(
                name: "CurrentStatus",
                table: "ProductOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                defaultValue: "Design",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
