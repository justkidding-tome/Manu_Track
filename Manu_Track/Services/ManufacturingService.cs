using Manu_Track.Models;
using Manu_Track.Models.DTOs;
using Manu_Track.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Services
{
    public class ManufacturingService
    {
        private readonly IBillOfMaterialRepository _bomRepository;
        private readonly IProductionStatusRepository _productionStatusRepository;
        private readonly IMaterialConsumptionRepository _materialConsumptionRepository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IProductOrderRepository _productOrderRepository;
        private readonly ApplicationDBContext _context;

        public ManufacturingService(
            IBillOfMaterialRepository bomRepository,
            IProductionStatusRepository productionStatusRepository,
            IMaterialConsumptionRepository materialConsumptionRepository,
            IInventoryRepository inventoryRepository,
            IProductOrderRepository productOrderRepository,
            ApplicationDBContext context)
        {
            _bomRepository = bomRepository;
            _productionStatusRepository = productionStatusRepository;
            _materialConsumptionRepository = materialConsumptionRepository;
            _inventoryRepository = inventoryRepository;
            _productOrderRepository = productOrderRepository;
            _context = context;
        }

        /// <summary>
        /// Creates a Bill of Material for a product
        /// </summary>
        public async Task<(bool success, string message)> CreateBOMAsync(CreateBOMRequestDto request)
        {
            try
            {
                var bom = new BillOfMaterial
                {
                    ProductItem_Id = request.ProductItem_Id,
                    RawMaterial_Id = request.RawMaterial_Id,
                    QuantityRequired = request.QuantityRequired,
                    Unit = request.Unit,
                    Notes = request.Notes
                };

                await _bomRepository.AddAsync(bom);
                return (true, "Bill of Material created successfully");
            }
            catch (Exception ex)
            {
                return (false, $"Error creating BOM: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates production status and tracks progress through workflow
        /// </summary>
        public async Task<(bool success, string message)> UpdateProductionStatusAsync(UpdateProductionStatusRequestDto request)
        {
            try
            {
                var productOrder = await _context.ProductOrders.FindAsync(request.ProductOrder_Id);
                if (productOrder == null)
                    return (false, "Product order not found");

                // Create new status entry
                var productionStatus = new ProductionStatus
                {
                    ProductOrder_Id = request.ProductOrder_Id,
                    Status = request.Status,
                    ProgressPercentage = request.ProgressPercentage,
                    Notes = request.Notes,
                    ExpectedCompletionDate = request.ExpectedCompletionDate,
                    TransitionDate = DateTime.UtcNow
                };

                await _productionStatusRepository.AddAsync(productionStatus);

                // Update the ProductOrder with current status
                productOrder.CurrentStatus = request.Status;
                productOrder.OverallProgress = request.ProgressPercentage;

                if (request.Status == "Completed")
                {
                    productOrder.CompletedAt = DateTime.UtcNow;
                    productionStatus.ActualCompletionDate = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                return (true, "Production status updated successfully");
            }
            catch (Exception ex)
            {
                return (false, $"Error updating production status: {ex.Message}");
            }
        }

        /// <summary>
        /// Consumes raw material from inventory during production
        /// Automatically deducts from inventory
        /// </summary>
        public async Task<(bool success, string message)> ConsumeRawMaterialAsync(ConsumeRawMaterialRequestDto request)
        {
            try
            {
                var productOrder = await _context.ProductOrders.FindAsync(request.ProductOrder_Id);
                if (productOrder == null)
                    return (false, "Product order not found");

                var inventory = await _context.Inventories.FindAsync(request.Inventory_Id);
                if (inventory == null)
                    return (false, "Inventory item not found");

                // Check if sufficient quantity is available
                if (inventory.CurrentQuantity < request.QuantityConsumed)
                    return (false, $"Insufficient inventory. Available: {inventory.CurrentQuantity}, Required: {request.QuantityConsumed}");

                // Create consumption record
                var consumption = new MaterialConsumption
                {
                    ProductOrder_Id = request.ProductOrder_Id,
                    Inventory_Id = request.Inventory_Id,
                    QuantityConsumed = request.QuantityConsumed,
                    ConsumptionDate = DateTime.UtcNow,
                    Notes = request.Notes
                };

                await _materialConsumptionRepository.AddAsync(consumption);

                // Deduct from inventory
                inventory.CurrentQuantity -= (int)request.QuantityConsumed;
                inventory.LastUpdatedAt = DateTime.UtcNow;

                // Create stock transaction record
                var transaction = new StockTransaction
                {
                    Inventory_Id = request.Inventory_Id,
                    TransactionType = "Consumption",
                    Quantity = (int)request.QuantityConsumed,
                    TransactionDate = DateTime.UtcNow,
                    Reason = $"Consumed for Order {productOrder.OrderNumber}: {request.Notes}",
                    User_Id = 1 // This should come from the current user context
                };

                await _context.StockTransactions.AddAsync(transaction);
                await _context.SaveChangesAsync();

                return (true, "Raw material consumed successfully");
            }
            catch (Exception ex)
            {
                return (false, $"Error consuming raw material: {ex.Message}");
            }
        }

        /// <summary>
        /// Checks if all BOM requirements are met before production starts
        /// </summary>
        public async Task<(bool canProceed, List<string> shortages)> ValidateBOMMaterialsAsync(int productOrderId)
        {
            try
            {
                var productOrder = await _context.ProductOrders.FindAsync(productOrderId);
                if (productOrder == null)
                    return (false, new List<string> { "Product order not found" });

                // Get product item by name
                var product = await _context.ProductItems
                    .FirstOrDefaultAsync(p => p.ProdName == productOrder.ProductName);
                
                if (product == null)
                    return (false, new List<string> { "Product definition not found" });

                var boms = await _bomRepository.GetByProductItemAsync(product.ProductItem_Id);
                var shortages = new List<string>();

                foreach (var bom in boms)
                {
                    var requiredQuantity = bom.QuantityRequired * productOrder.Quantity;
                    var rawMaterial = await _context.Inventories.FirstOrDefaultAsync(i => i.ProductItem_Id == bom.RawMaterial_Id);

                    if (rawMaterial == null || rawMaterial.CurrentQuantity < (int)requiredQuantity)
                    {
                        var available = rawMaterial?.CurrentQuantity ?? 0;
                        var materialName = await _context.ProductItems.FindAsync(bom.RawMaterial_Id);
                        shortages.Add($"{materialName?.ProdName ?? "Unknown"}: Need {requiredQuantity}, Available {available}");
                    }
                }

                return (shortages.Count == 0, shortages);
            }
            catch (Exception ex)
            {
                return (false, new List<string> { $"Error validating BOM: {ex.Message}" });
            }
        }

        /// <summary>
        /// Calculates production cost based on material consumption
        /// </summary>
        public async Task<decimal> CalculateProductionCostAsync(int productOrderId)
        {
            try
            {
                var consumptions = await _materialConsumptionRepository.GetByProductOrderAsync(productOrderId);
                decimal totalCost = 0;

                foreach (var consumption in consumptions)
                {
                    var inventory = await _context.Inventories
                        .Include(i => i.ProductItem)
                        .FirstOrDefaultAsync(i => i.Inventory_Id == consumption.Inventory_Id);

                    if (inventory != null)
                    {
                        totalCost += consumption.QuantityConsumed * (decimal)inventory.ProductItem.UnitCost;
                    }
                }

                return totalCost;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Gets production status timeline for an order
        /// </summary>
        public async Task<List<ProductionStatusDto>> GetProductionTimelineAsync(int productOrderId)
        {
            var statuses = await _productionStatusRepository.GetByProductOrderAsync(productOrderId);
            return statuses.Select(s => new ProductionStatusDto
            {
                ProductionStatus_Id = s.ProductionStatus_Id,
                ProductOrder_Id = s.ProductOrder_Id,
                Status = s.Status,
                ProgressPercentage = s.ProgressPercentage,
                Notes = s.Notes,
                TransitionDate = s.TransitionDate,
                ExpectedCompletionDate = s.ExpectedCompletionDate,
                ActualCompletionDate = s.ActualCompletionDate
            }).ToList();
        }
    }
}
