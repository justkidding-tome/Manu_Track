using Manu_Track.Models;
using Manu_Track.Models.ViewModels;
using Manu_Track.Repositories;
using Manu_Track.Services;
using Manu_Track.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Controllers
{
    [AuthorizeRole("inventory", "admin")]
    public class InventoryController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly IStockTransactionRepository _stockTransactionRepository;
        private readonly ILowStockAlertService _lowStockAlertService;
        private readonly IInventoryExportService _inventoryExportService;

        public InventoryController(
            ApplicationDBContext context, 
            IStockTransactionRepository stockTransactionRepository,
            ILowStockAlertService lowStockAlertService,
            IInventoryExportService inventoryExportService)
        {
            _context = context;
            _stockTransactionRepository = stockTransactionRepository;
            _lowStockAlertService = lowStockAlertService;
            _inventoryExportService = inventoryExportService;
        }

        [HttpGet]
        public async Task<IActionResult> GetInventoryProducts()
        {
            try
            {
                var products = await _context.Inventories
                    .Include(i => i.ProductItem)
                    .Where(i => i.ProductItem != null)
                    .Select(i => new
                    {
                        id = i.ProductItem.ProductItem_Id,
                        name = i.ProductItem.ProdName,
                        quantity = i.CurrentQuantity,
                        category = i.ProductItem.Category,
                        location = i.Location,
                        productId = i.ProductItem.ProductItem_Id,
                        price = i.ProductItem.UnitCost,
                        description = i.ProductItem.Description ?? ""
                    })
                    .ToListAsync();

                return Json(products);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            // Get all inventory items with their product details
            var inventoryItems = await _context.Inventories
                .Include(i => i.ProductItem)
                .ToListAsync();

            // Get low stock items
            var lowStockItems = inventoryItems
                .Where(i => i.CurrentQuantity <= i.MinimumQuantity)
                .OrderBy(i => i.CurrentQuantity)
                .ToList();

            // Calculate total inventory value
            decimal totalInventoryValue = inventoryItems.Sum(i => i.CurrentQuantity * (i.ProductItem?.UnitCost ?? 0));

            // Map to view model
            var dashboardViewModel = new
            {
                LowStockCount = lowStockItems.Count,
                TotalInventoryValue = totalInventoryValue,
                StockHealth = lowStockItems.Count == 0 ? "Healthy" : lowStockItems.Count <= 3 ? "Caution" : "Critical",
                LowStockItems = lowStockItems.Select(i => new
                {
                    Inventory_Id = i.Inventory_Id,
                    ProductName = i.ProductItem?.ProdName ?? "Unknown",
                    SKU = i.ProductItem?.ProductItem_Id.ToString() ?? "N/A",
                    CurrentQuantity = i.CurrentQuantity,
                    MinimumQuantity = i.MinimumQuantity,
                    Category = i.Category,
                    Location = i.Location
                }).Take(10).ToList()
            };

            return View(dashboardViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> RawMaterialsInventory()
        {
            var inventoryItems = await _context.Inventories
                .Include(i => i.ProductItem)
                .Where(i => i.ProductItem != null)
                .OrderBy(i => i.ProductItem!.ProdName)
                .ToListAsync();

            ViewBag.InventoryItems = inventoryItems;
            ViewBag.TotalItems = inventoryItems.Count;
            ViewBag.LowStockCount = inventoryItems.Count(i => i.CurrentQuantity <= i.MinimumQuantity);
            ViewBag.TotalValue = inventoryItems.Sum(i => i.CurrentQuantity * (i.ProductItem != null ? i.ProductItem.UnitCost : 0));

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> FinishedGoods()
        {
            var inventoryItems = await _context.Inventories
                .Include(i => i.ProductItem)
                .Where(i => i.ProductItem != null)
                .OrderBy(i => i.ProductItem!.ProdName)
                .ToListAsync();

            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            var soldQuantities = await _context.SaleItems
                .Where(si => si.SaleTransaction.Status != "Cancelled"
                             && si.SaleTransaction.TransactionDate >= thirtyDaysAgo)
                .GroupBy(si => si.Inventory_Id)
                .Select(g => new { InventoryId = g.Key, SoldQty = g.Sum(si => si.Quantity) })
                .ToListAsync();

            var soldDict = soldQuantities.ToDictionary(x => x.InventoryId, x => x.SoldQty);

            ViewBag.InventoryItems = inventoryItems;
            ViewBag.SoldQuantities = soldDict;
            ViewBag.TotalItems = inventoryItems.Count;
            ViewBag.LowStockCount = inventoryItems.Count(i => i.CurrentQuantity <= i.MinimumQuantity);
            ViewBag.OutOfStockCount = inventoryItems.Count(i => i.CurrentQuantity == 0);
            ViewBag.TotalValue = inventoryItems.Sum(i => i.CurrentQuantity * (i.ProductItem?.UnitCost ?? 0));

            return View();
        }

        [HttpGet]
        public IActionResult StockInOut()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Adjustment()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LowStockAlerts()
        {
            return View();
        }

        [HttpGet]
        public IActionResult MovementHistory()
        {
            return View();
        }

        [HttpGet]
        public IActionResult InventoryReports()
        {
            return View();
        }


        [HttpGet]
        public IActionResult ProductManagement()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(string prodName, string unit, string category, decimal unitCost, string description = "", string brand = "", string specifications = "", string supplier = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(prodName) || string.IsNullOrWhiteSpace(category))
                {
                    TempData["Error"] = "Product name and category are required.";
                    return RedirectToAction("ProductManagement");
                }

                // Create the product item
                var productItem = new ProductItem
                {
                    ProdName = prodName,
                    Unit = unit ?? "piece",
                    Category = category,
                    UnitCost = unitCost,
                    Description = description ?? "",
                    Brand = brand,
                    Specifications = specifications,
                    Supplier = supplier,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.ProductItems.Add(productItem);
                await _context.SaveChangesAsync();

                // Automatically create an Inventory entry for the new product
                // This links the product to StockIn/StockOut and Sales modules
                var inventory = new Inventory
                {
                    ProductItem_Id = productItem.ProductItem_Id,
                    Category = category,
                    CurrentQuantity = 0,
                    MinimumQuantity = 10,
                    Location = "Warehouse",
                    LastUpdatedAt = DateTime.UtcNow
                };

                _context.Inventories.Add(inventory);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Product '{prodName}' added successfully. You can now Stock In this product.";
                return RedirectToAction("ProductManagement");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error adding product: {ex.Message}";
                return RedirectToAction("ProductManagement");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(int id, string prodName, string unit, string category, decimal unitCost, string description = "")
        {
            try
            {
                var productItem = await _context.ProductItems.FindAsync(id);
                if (productItem == null)
                {
                    TempData["Error"] = "Product not found.";
                    return RedirectToAction("ProductManagement");
                }

                productItem.ProdName = prodName;
                productItem.Unit = unit ?? "pcs";
                productItem.Category = category;
                productItem.UnitCost = unitCost;
                productItem.Description = description ?? "";
                productItem.UpdatedAt = DateTime.UtcNow;

                // Also update the inventory category if it exists
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(i => i.ProductItem_Id == id);
                if (inventory != null)
                {
                    inventory.Category = category;
                    inventory.LastUpdatedAt = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = $"Product '{prodName}' updated successfully.";
                return RedirectToAction("ProductManagement");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating product: {ex.Message}";
                return RedirectToAction("ProductManagement");
            }
        }

        [HttpPost]
        public async Task<IActionResult> StockIn(int ProductId, int Quantity, decimal Price, string SupplierName = "", string ReferenceNumber = "", string Notes = "")
        {
            if (ProductId <= 0 || Quantity <= 0)
            {
                TempData["Error"] = "Product and quantity are required.";
                return RedirectToAction("StockInOut");
            }

            // Get UserId from session (stored as string)
            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId) || userId == 0)
            {
                TempData["Error"] = "User not authenticated. Please log in again.";
                return RedirectToAction("Login", "Account");
            }

            var inventory = await _context.Inventories
                .Include(i => i.ProductItem)
                .FirstOrDefaultAsync(i => i.ProductItem.ProductItem_Id == ProductId);

            if (inventory == null)
            {
                TempData["Error"] = "Product not found in inventory.";
                return RedirectToAction("StockInOut");
            }

            var reason = $"Stock In - {Notes}".Trim().TrimEnd('-', ' ');
            
            var transaction = new StockTransaction
            {
                Inventory_Id = inventory.Inventory_Id,
                User_Id = userId,
                TransactionType = "IN",
                Quantity = Quantity,
                Reason = reason,
                TransactionDate = DateTime.UtcNow
            };

            _context.StockTransactions.Add(transaction);
            inventory.CurrentQuantity += Quantity;
            inventory.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Stock in recorded successfully. Added {Quantity} units of {inventory.ProductItem?.ProdName}.";
            return RedirectToAction("StockMovementHistory");
        }

        [HttpPost]
        public async Task<IActionResult> StockOut(int ProductId, int Quantity, string Department, string RecipientName, string Notes)
        {
            if (ProductId <= 0 || Quantity <= 0)
            {
                TempData["Error"] = "Product and quantity are required.";
                return RedirectToAction("StockInOut");
            }

            // Get UserId from session (stored as string)
            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId) || userId == 0)
            {
                TempData["Error"] = "User not authenticated. Please log in again.";
                return RedirectToAction("Login", "Account");
            }

            var inventory = await _context.Inventories
                .Include(i => i.ProductItem)
                .FirstOrDefaultAsync(i => i.ProductItem.ProductItem_Id == ProductId);
            
            if (inventory == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction("StockInOut");
            }

            if (inventory.CurrentQuantity < Quantity)
            {
                TempData["Error"] = $"Insufficient stock. Available: {inventory.CurrentQuantity}";
                return RedirectToAction("StockInOut");
            }

            var transaction = new StockTransaction
            {
                Inventory_Id = inventory.Inventory_Id,
                User_Id = userId,
                TransactionType = "OUT",
                Quantity = Quantity,
                Reason = $"Issued to {Department} - Recipient: {RecipientName}. {Notes}",
                TransactionDate = DateTime.UtcNow
            };

            _context.StockTransactions.Add(transaction);
            inventory.CurrentQuantity -= Quantity;
            inventory.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Stock out recorded successfully. Issued {Quantity} units of {inventory.ProductItem?.ProdName}.";
            return RedirectToAction("StockMovementHistory");
        }



        [HttpGet]
        public async Task<IActionResult> StockMovementHistory(string filterMaterial, string filterType, DateTime? filterDate)
        {
            var allTransactions = await _context.StockTransactions
                .Include(st => st.User)
                .Include(st => st.Inventory)
                    .ThenInclude(i => i.ProductItem)
                .OrderByDescending(st => st.TransactionDate)
                .ToListAsync();

            if (!string.IsNullOrEmpty(filterMaterial))
            {
                allTransactions = allTransactions
                    .Where(st => st.Inventory_Id.ToString() == filterMaterial)
                    .ToList();
            }

            if (!string.IsNullOrEmpty(filterType))
            {
                allTransactions = allTransactions
                    .Where(st => st.TransactionType == filterType)
                    .ToList();
            }

            if (filterDate.HasValue)
            {
                allTransactions = allTransactions
                    .Where(st => st.TransactionDate.Date == filterDate.Value.Date)
                    .ToList();
            }

            var viewModel = allTransactions.Select(st => new StockTransactionViewModel
            {
                StockTrans_Id = st.StockTrans_Id,
                Inventory_Id = st.Inventory_Id,
                User_Id = st.User_Id,
                TransactionType = st.TransactionType,
                Quantity = st.Quantity,
                Reason = st.Reason,
                TransactionDate = st.TransactionDate,
                ProductName = st.Inventory?.ProductItem?.ProdName ?? "Unknown",
                UserName = st.User != null ? $"{st.User.FirstName} {st.User.LastName}" : "Unknown",
                CurrentInventoryLevel = st.Inventory?.CurrentQuantity ?? 0
            }).ToList();

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> StockAdjustment(int ProductId, int AdjustedQuantity, string Reason, string AdjustmentType)
        {
            if (ProductId <= 0 || string.IsNullOrWhiteSpace(Reason))
            {
                TempData["Error"] = "Product and reason are required.";
                return RedirectToAction("Adjustment");
            }

            // Get UserId from session (stored as string)
            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId) || userId == 0)
            {
                TempData["Error"] = "User not authenticated. Please log in again.";
                return RedirectToAction("Login", "Account");
            }

            var inventory = await _context.Inventories
                .Include(i => i.ProductItem)
                .FirstOrDefaultAsync(i => i.ProductItem.ProductItem_Id == ProductId);

            if (inventory == null)
            {
                TempData["Error"] = "Product not found in inventory.";
                return RedirectToAction("Adjustment");
            }


            int previousQuantity = inventory.CurrentQuantity;
            int quantityDifference = AdjustedQuantity - previousQuantity;

            // Determine transaction type based on adjustment
            string transactionType = quantityDifference >= 0 ? "ADJUSTMENT_IN" : "ADJUSTMENT_OUT";
            string reasonWithType = $"[{AdjustmentType}] {Reason} (Previous: {previousQuantity}, New: {AdjustedQuantity})";

            var transaction = new StockTransaction
            {
                Inventory_Id = inventory.Inventory_Id,
                User_Id = userId,
                TransactionType = transactionType,
                Quantity = Math.Abs(quantityDifference),
                Reason = reasonWithType,
                TransactionDate = DateTime.UtcNow
            };

            _context.StockTransactions.Add(transaction);
            inventory.CurrentQuantity = AdjustedQuantity;
            inventory.LastUpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            string changeText = quantityDifference >= 0 ? $"+{quantityDifference}" : $"{quantityDifference}";
            TempData["Success"] = $"Stock adjustment recorded successfully. {inventory.ProductItem?.ProdName}: {previousQuantity} ? {AdjustedQuantity} ({changeText})";
            return RedirectToAction("StockMovementHistory");
        }

        [HttpGet]
        public async Task<IActionResult> GetAdjustmentHistory()
        {
            try
            {
                var adjustments = await _context.StockTransactions
                    .Where(st => st.TransactionType.Contains("ADJUSTMENT"))
                    .Include(st => st.User)
                    .Include(st => st.Inventory)
                        .ThenInclude(i => i.ProductItem)
                    .OrderByDescending(st => st.TransactionDate)
                    .Take(50)
                    .Select(st => new
                    {
                        id = st.StockTrans_Id,
                        productName = st.Inventory.ProductItem.ProdName ?? "Unknown",
                        transactionType = st.TransactionType,
                        quantity = st.Quantity,
                        reason = st.Reason,
                        adjustedBy = st.User != null ? $"{st.User.FirstName} {st.User.LastName}" : "Unknown",
                        adjustedDate = st.TransactionDate.ToString("MMM dd, yyyy HH:mm")
                    })
                    .ToListAsync();

                return Json(new { success = true, data = adjustments });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetInventoryReportData(string? reportType, string? category, string? startDate, string? endDate)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole.ToLower() != "inventory" && userRole.ToLower() != "admin"))
            {
                return Json(new { success = false, message = "You are not authorized to access this report." });
            }

            try
            {
                var query = _context.Inventories
                    .Include(i => i.ProductItem)
                    .AsQueryable();

                // Apply category filter
                if (!string.IsNullOrEmpty(category) && category != "All Categories")
                {
                    query = query.Where(i => i.Category == category);
                }

                // Apply date range filter if provided
                if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var start))
                {
                    // Filter transactions by start date
                }

                if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var end))
                {
                    // Filter transactions by end date
                }

                var inventoryItems = await query.ToListAsync();

                // Calculate metrics
                decimal totalValuation = inventoryItems.Sum(i => i.CurrentQuantity * (i.ProductItem?.UnitCost ?? 0));
                int lowStockCount = inventoryItems.Count(i => i.CurrentQuantity <= i.MinimumQuantity);
                int totalItems = inventoryItems.Count;
                double stockHealthPercent = totalItems > 0
                    ? Math.Round((double)(totalItems - lowStockCount) / totalItems * 100, 1)
                    : 100;

                // Get last month's valuation for comparison
                var lastMonthTransactions = await _context.StockTransactions
                    .Where(st => st.TransactionDate >= DateTime.UtcNow.AddMonths(-1))
                    .Include(st => st.Inventory)
                        .ThenInclude(i => i.ProductItem)
                    .ToListAsync();

                decimal lastMonthChange = lastMonthTransactions
                    .Where(st => st.TransactionType == "IN")
                    .Sum(st => st.Quantity * (st.Inventory?.ProductItem?.UnitCost ?? 0))
                    - lastMonthTransactions
                    .Where(st => st.TransactionType == "OUT")
                    .Sum(st => st.Quantity * (st.Inventory?.ProductItem?.UnitCost ?? 0));

                // Calculate turnover (total OUT transactions / average inventory)
                var yearTransactions = await _context.StockTransactions
                    .Where(st => st.TransactionDate >= DateTime.UtcNow.AddYears(-1) && st.TransactionType == "OUT")
                    .SumAsync(st => st.Quantity);

                double avgInventory = totalItems > 0 ? inventoryItems.Average(i => i.CurrentQuantity) : 1;
                double turnoverRate = avgInventory > 0 ? Math.Round(yearTransactions / avgInventory, 1) : 0;

                string efficiencyRating = turnoverRate >= 4 ? "Optimal" : turnoverRate >= 2 ? "Good" : "Needs Improvement";

                // Build stock level items
                var stockItems = inventoryItems.Select(i =>
                {
                    int maxQuantity = Math.Max(i.MinimumQuantity * 10, 100);
                    double healthPercent = maxQuantity > 0 ? (double)i.CurrentQuantity / maxQuantity * 100 : 0;
                    string status = i.CurrentQuantity <= i.MinimumQuantity ? "LOW STOCK" : "OPTIMAL";

                    return new
                    {
                        name = i.ProductItem?.ProdName ?? "Unknown",
                        sku = $"#{i.ProductItem?.Category?.Substring(0, Math.Min(2, i.ProductItem?.Category?.Length ?? 0)).ToUpper()}-{i.ProductItem?.ProductItem_Id:D3}",
                        category = i.Category ?? "Uncategorized",
                        quantity = i.CurrentQuantity,
                        maxQuantity = maxQuantity,
                        healthPercent = Math.Round(healthPercent, 1),
                        unitCost = i.ProductItem?.UnitCost ?? 0,
                        totalValue = i.CurrentQuantity * (i.ProductItem?.UnitCost ?? 0),
                        status = status
                    };
                }).OrderBy(i => i.status == "LOW STOCK" ? 0 : 1).ThenBy(i => i.name).ToList();

                // Get consumption trends (last 6 months)
                var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
                var consumptionData = await _context.StockTransactions
                    .Where(st => st.TransactionType == "OUT" && st.TransactionDate >= sixMonthsAgo)
                    .Include(st => st.Inventory)
                        .ThenInclude(i => i.ProductItem)
                    .GroupBy(st => new { st.Inventory.ProductItem.ProdName, Month = st.TransactionDate.Month })
                    .Select(g => new
                    {
                        ProductName = g.Key.ProdName,
                        Month = g.Key.Month,
                        TotalQuantity = g.Sum(st => st.Quantity)
                    })
                    .ToListAsync();

                // Pivot consumption data by product
                var consumptionTrends = consumptionData
                    .GroupBy(c => c.ProductName)
                    .Select(g =>
                    {
                        var monthlyData = new int[6];
                        var currentMonth = DateTime.UtcNow.Month;
                        foreach (var item in g)
                        {
                            int monthIndex = (item.Month - currentMonth + 12 + 6) % 12;
                            if (monthIndex >= 0 && monthIndex < 6)
                            {
                                monthlyData[monthIndex] = item.TotalQuantity;
                            }
                        }
                        double avgPerMonth = monthlyData.Average();

                        return new
                        {
                            productName = g.Key ?? "Unknown",
                            monthlyData = monthlyData,
                            avgPerMonth = Math.Round(avgPerMonth, 1)
                        };
                    })
                    .OrderByDescending(c => c.avgPerMonth)
                    .Take(10)
                    .ToList();

                // Get month labels
                var monthLabels = Enumerable.Range(0, 6)
                    .Select(i => DateTime.UtcNow.AddMonths(-5 + i).ToString("MMM"))
                    .ToArray();

                return Json(new
                {
                    success = true,
                    totalValuation = totalValuation,
                    lastMonthChange = lastMonthChange,
                    turnoverRate = turnoverRate,
                    efficiencyRating = efficiencyRating,
                    stockHealthPercent = stockHealthPercent,
                    lowStockCount = lowStockCount,
                    stockItems = stockItems,
                    consumptionTrends = consumptionTrends,
                    monthLabels = monthLabels
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [Route("Inventory/GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _context.ProductItems
                    .Select(p => new
                    {
                        productItem_Id = p.ProductItem_Id,
                        prodName = p.ProdName,
                        category = p.Category,
                        unit = p.Unit,
                        unitCost = p.UnitCost,
                        description = p.Description,
                        brand = p.Brand,
                        specifications = p.Specifications,
                        supplier = p.Supplier,
                        createdAt = p.CreatedAt,
                        updatedAt = p.UpdatedAt,
                        hasBOM = _context.BillOfMaterials.Any(b => b.ProductItem_Id == p.ProductItem_Id),
                        bomItemCount = _context.BillOfMaterials.Count(b => b.ProductItem_Id == p.ProductItem_Id),
                        totalBOMCost = _context.BillOfMaterials
                            .Where(b => b.ProductItem_Id == p.ProductItem_Id)
                            .Join(_context.ProductItems,
                                bom => bom.RawMaterial_Id,
                                rm => rm.ProductItem_Id,
                                (bom, rm) => bom.QuantityRequired * rm.UnitCost)
                            .Sum()
                    })
                    .ToListAsync();
                
                return Json(new { success = true, data = products });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Inventory/SyncProductsToInventory")]
        public async Task<IActionResult> SyncProductsToInventory()
        {
            try
            {
                // Find products that don't have inventory records
                var productsWithoutInventory = await _context.ProductItems
                    .Where(p => !_context.Inventories.Any(i => i.ProductItem_Id == p.ProductItem_Id))
                    .ToListAsync();

                int syncedCount = 0;
                foreach (var product in productsWithoutInventory)
                {
                    var inventory = new Inventory
                    {
                        ProductItem_Id = product.ProductItem_Id,
                        Category = product.Category,
                        CurrentQuantity = 0,
                        MinimumQuantity = 10,
                        Location = "Warehouse",
                        LastUpdatedAt = DateTime.UtcNow
                    };
                    _context.Inventories.Add(inventory);
                    syncedCount++;
                }

                if (syncedCount > 0)
                {
                    await _context.SaveChangesAsync();
                }

                return Json(new { 
                    success = true, 
                    message = $"Synced {syncedCount} products to inventory.",
                    syncedCount = syncedCount 
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #region Low Stock Alerts

        [HttpGet]
        public async Task<IActionResult> GetLowStockAlerts(string? priority = null)
        {
            try
            {
                var alerts = string.IsNullOrEmpty(priority) || priority == "all"
                    ? await _lowStockAlertService.GetLowStockAlertsAsync()
                    : await _lowStockAlertService.GetAlertsByPriorityAsync(priority);

                return Json(new { success = true, data = alerts });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAlertSummary()
        {
            try
            {
                var summary = await _lowStockAlertService.GetAlertSummaryAsync();
                return Json(new { success = true, data = summary });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCriticalAlerts()
        {
            try
            {
                var alerts = await _lowStockAlertService.GetCriticalStockAlertsAsync();
                return Json(new { success = true, data = alerts, count = alerts.Count });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AcknowledgeAlert(int inventoryId)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            var result = await _lowStockAlertService.AcknowledgeAlertAsync(inventoryId, userId);

            return Json(new { success = result });
        }

        #endregion

        #region Export Features

        [HttpGet]
        public async Task<IActionResult> ExportStockLevels(string? category = null)
        {
            var csvData = await _inventoryExportService.ExportStockLevelsToCsvAsync(category);
            var fileName = $"stock_levels_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(csvData, "text/csv", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> ExportLowStockAlerts()
        {
            var csvData = await _inventoryExportService.ExportLowStockAlertsToCsvAsync();
            var fileName = $"low_stock_alerts_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(csvData, "text/csv", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> ExportStockMovements(DateTime? startDate = null, DateTime? endDate = null)
        {
            var csvData = await _inventoryExportService.ExportStockMovementHistoryToCsvAsync(startDate, endDate);
            var fileName = $"stock_movements_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(csvData, "text/csv", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> ExportInventoryValuation()
        {
            var csvData = await _inventoryExportService.ExportInventoryValuationToCsvAsync();
            var fileName = $"inventory_valuation_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(csvData, "text/csv", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> PrintStockReport(string? category = null)
        {
            var html = await _inventoryExportService.GenerateStockLevelReportHtmlAsync(category);
            return Content(html, "text/html");
        }

        #endregion
    }
}
