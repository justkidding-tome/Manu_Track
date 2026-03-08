using Manu_Track.Models;
using Manu_Track.Models.DTOs;
using Manu_Track.Services;
using Manu_Track.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Controllers
{
    [AuthorizeRole("sales", "admin")]
    public class SalesController : Controller
    {
        private readonly ApplicationDBContext _context;

        public SalesController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ProductAvailability()
        {
            return View();
        }

        [HttpGet]
        public IActionResult InvoicesReceipts()
        {
            return View();
        }

        [HttpGet]
        public IActionResult SalesReports()
        {
            return View();
        }

        [HttpGet]
        public IActionResult NewSale()
        {
            return View();
        }

        [HttpGet]
        public IActionResult SalesTransactions()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ReturnsRefunds()
        {
            return View();
        }

        /// <summary>
        /// Get all products with available inventory for sales
        /// </summary>
        [HttpGet]
        [Route("api/sales/available-products")]
        public async Task<IActionResult> GetAvailableProductsLegacy()
        {
            try
            {
                var products = await _context.Inventories
                    .Include(i => i.ProductItem)
                    .Where(i => i.ProductItem != null && i.CurrentQuantity > 0)
                    .Select(i => new
                    {
                        id = i.ProductItem.ProductItem_Id,
                        productId = i.ProductItem.ProductItem_Id,
                        name = i.ProductItem.ProdName,
                        quantity = i.CurrentQuantity,
                        availableQuantity = i.CurrentQuantity,
                        category = i.ProductItem.Category,
                        price = i.ProductItem.UnitCost,
                        unit = i.ProductItem.Unit,
                        location = i.Location,
                        description = i.ProductItem.Description ?? "",
                        inventoryId = i.Inventory_Id
                    })
                    .OrderBy(p => p.name)
                    .ToListAsync();

                return Json(new { success = true, data = products });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get all sales orders with pagination and filtering
        /// </summary>
        [HttpGet]
        [Route("Sales/GetAllOrders")]
        public async Task<IActionResult> GetAllOrders(int pageNumber = 1, int pageSize = 10, string searchTerm = "", bool includeArchived = false)
        {
            try
            {
                var query = _context.ProductOrders.AsQueryable();

                if (!includeArchived)
                    query = query.Where(po => !po.IsArchived);

                if (!string.IsNullOrEmpty(searchTerm))
                    query = query.Where(po => po.OrderNumber.Contains(searchTerm) || po.ProductName.Contains(searchTerm));

                var totalCount = await query.CountAsync();
                var orders = await query
                    .OrderByDescending(po => po.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    data = orders,
                    totalCount = totalCount,
                    pageNumber = pageNumber,
                    pageSize = pageSize,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Create a new sales order
        /// </summary>
        [HttpPost]
        [Route("Sales/CreateOrder")]
        public async Task<IActionResult> CreateOrder([FromBody] ProductOrder model)
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Invalid data", errors = ModelState.Values.SelectMany(v => v.Errors) });
                }

                model.CreatedAt = DateTime.UtcNow;
                model.IsArchived = false;

                _context.ProductOrders.Add(model);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Order created successfully",
                    data = model
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error creating order: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get order details by ID
        /// </summary>
        [HttpGet]
        [Route("Sales/GetOrder/{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var order = await _context.ProductOrders
                    .Include(po => po.ProductTasks)
                    .Include(po => po.ProductIssues)
                    .FirstOrDefaultAsync(po => po.ProdOrder_Id == id);

                if (order == null)
                    return Json(new { success = false, message = "Order not found" });

                return Json(new { success = true, data = order });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Update sales order details
        /// </summary>
        [HttpPut]
        [Route("Sales/UpdateOrder/{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] ProductOrder model)
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var existingOrder = await _context.ProductOrders.FindAsync(id);

                if (existingOrder == null)
                    return Json(new { success = false, message = "Order not found" });

                existingOrder.ProductName = model.ProductName;
                existingOrder.Quantity = model.Quantity;
                existingOrder.Sales = model.Sales;
                existingOrder.DueDate = model.DueDate;
                existingOrder.Notes = model.Notes;

                _context.ProductOrders.Update(existingOrder);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Order updated successfully", data = existingOrder });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error updating order: {ex.Message}" });
            }
        }

        /// <summary>
        /// Mark order as completed
        /// </summary>
        [HttpPut]
        [Route("Sales/CompleteOrder/{id}")]
        public async Task<IActionResult> CompleteOrder(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var order = await _context.ProductOrders.FindAsync(id);

                if (order == null)
                    return Json(new { success = false, message = "Order not found" });

                if (order.CompletedAt.HasValue)
                    return Json(new { success = false, message = "Order is already completed" });

                order.CompletedAt = DateTime.UtcNow;
                _context.ProductOrders.Update(order);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Order marked as completed", data = order });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Delete or archive a sales order
        /// </summary>
        [HttpDelete]
        [Route("Sales/DeleteOrder/{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var order = await _context.ProductOrders.FindAsync(id);

                if (order == null)
                    return Json(new { success = false, message = "Order not found" });

                order.IsArchived = true;
                _context.ProductOrders.Update(order);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Order archived successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get orders by status
        /// </summary>
        [HttpGet]
        [Route("Sales/GetOrdersByStatus")]
        public async Task<IActionResult> GetOrdersByStatus(string status = "pending")
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var orders = new List<ProductOrder>();

                if (status.ToLower() == "pending")
                {
                    orders = await _context.ProductOrders
                        .Where(po => !po.CompletedAt.HasValue && !po.IsArchived)
                        .OrderByDescending(po => po.CreatedAt)
                        .ToListAsync();
                }
                else if (status.ToLower() == "completed")
                {
                    orders = await _context.ProductOrders
                        .Where(po => po.CompletedAt.HasValue && !po.IsArchived)
                        .OrderByDescending(po => po.CompletedAt)
                        .ToListAsync();
                }
                else if (status.ToLower() == "archived")
                {
                    orders = await _context.ProductOrders
                        .Where(po => po.IsArchived)
                        .OrderByDescending(po => po.CreatedAt)
                        .ToListAsync();
                }

                return Json(new { success = true, data = orders, count = orders.Count });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get available products from inventory for sales
        /// </summary>
        [HttpGet]
        [Route("Sales/GetAvailableProducts")]
        public async Task<IActionResult> GetAvailableProducts(string searchTerm = "", bool includeAll = false)
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var query = _context.Inventories
                    .Include(i => i.ProductItem)
                    .Where(i => i.ProductItem != null);

                if (!includeAll)
                    query = query.Where(i => i.CurrentQuantity > 0);

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(i => i.ProductItem.ProdName.Contains(searchTerm) ||
                                             i.Category.Contains(searchTerm));
                }

                var availableProducts = await query
                    .Select(i => new
                    {
                        id = i.ProductItem.ProductItem_Id,
                        inventoryId = i.Inventory_Id,
                        name = i.ProductItem.ProdName,
                        category = i.Category,
                        price = i.ProductItem.UnitCost,
                        availableQuantity = i.CurrentQuantity,
                        unit = i.ProductItem.Unit,
                        location = i.Location,
                        minimumQuantity = i.MinimumQuantity
                    })
                    .OrderBy(x => x.name)
                    .ToListAsync();

                return Json(new { success = true, data = availableProducts });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get recently stocked products (within last 24 hours)
        /// </summary>
        [HttpGet]
        [Route("Sales/GetRecentlyStockedProducts")]
        public async Task<IActionResult> GetRecentlyStockedProducts()
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var twentyFourHoursAgo = DateTime.UtcNow.AddHours(-24);
                
                var recentlyStockedProducts = await _context.StockTransactions
                    .Where(st => st.TransactionType == "IN" && st.TransactionDate >= twentyFourHoursAgo)
                    .Include(st => st.Inventory)
                        .ThenInclude(i => i.ProductItem)
                    .GroupBy(st => st.Inventory_Id)
                    .Select(g => new
                    {
                        inventoryId = g.Key,
                        id = g.First().Inventory.ProductItem.ProductItem_Id,
                        name = g.First().Inventory.ProductItem.ProdName,
                        category = g.First().Inventory.Category,
                        price = g.First().Inventory.ProductItem.UnitCost,
                        availableQuantity = g.First().Inventory.CurrentQuantity,
                        unit = g.First().Inventory.ProductItem.Unit,
                        location = g.First().Inventory.Location,
                        recentStockInQuantity = g.Sum(st => st.Quantity),
                        lastStockInDate = g.Max(st => st.TransactionDate)
                    })
                    .OrderByDescending(x => x.lastStockInDate)
                    .ToListAsync();

                return Json(new { success = true, data = recentlyStockedProducts });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get product availability for sales
        /// </summary>
        [HttpGet]
        [Route("Sales/GetProductAvailability")]
        public async Task<IActionResult> GetProductAvailability()
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var availableProducts = await _context.ProductOrders
                    .Where(po => !po.IsArchived)
                    .GroupBy(po => po.ProductName)
                    .Select(g => new
                    {
                        ProductName = g.Key,
                        TotalOrdered = g.Sum(po => po.Quantity),
                        TotalRevenue = g.Sum(po => po.Sales),
                        OrderCount = g.Count(),
                        AveragePrice = g.Average(po => po.Sales)
                    })
                    .OrderByDescending(x => x.OrderCount)
                    .ToListAsync();

                return Json(new { success = true, data = availableProducts });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get overdue orders
        /// </summary>
        [HttpGet]
        [Route("Sales/GetOverdueOrders")]
        public async Task<IActionResult> GetOverdueOrders()
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var overdueOrders = await _context.ProductOrders
                    .Where(po => !po.CompletedAt.HasValue && po.DueDate < DateTime.UtcNow && !po.IsArchived)
                    .OrderBy(po => po.DueDate)
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    data = overdueOrders,
                    count = overdueOrders.Count
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get daily sales metrics for the Sales Dashboard
        /// </summary>
        [HttpGet]
        [Route("Sales/GetDailySalesMetrics")]
        public async Task<IActionResult> GetDailySalesMetrics()
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var today = DateTime.UtcNow.Date;
                
                // Get today's sale transactions
                var todayTransactions = await _context.SaleTransactions
                    .Include(st => st.SaleItems)
                    .Where(st => st.TransactionDate.Date == today && st.Status != "Cancelled")
                    .ToListAsync();

                var totalSales = todayTransactions.Sum(st => st.TotalAmount);
                var completedToday = todayTransactions.Count(st => st.Status == "Completed");
                var pendingToday = todayTransactions.Count(st => st.Status == "Pending");
                var averageSaleValue = todayTransactions.Count > 0 ? todayTransactions.Average(st => st.TotalAmount) : 0;

                // Get top products from sale items
                var allSaleItems = todayTransactions.SelectMany(st => st.SaleItems).ToList();
                var topProducts = allSaleItems
                    .GroupBy(si => si.ProductName)
                    .Select(g => new
                    {
                        product = g.Key,
                        count = g.Sum(si => si.Quantity),
                        revenue = g.Sum(si => si.TotalPrice),
                        avgPrice = g.Sum(si => si.Quantity) > 0 
                            ? g.Sum(si => si.TotalPrice) / g.Sum(si => si.Quantity) 
                            : 0
                    })
                    .OrderByDescending(x => x.revenue)
                    .Take(5)
                    .ToList();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        totalSales = totalSales,
                        pendingToday = pendingToday,
                        completedToday = completedToday,
                        averageSaleValue = averageSaleValue,
                        topProducts = topProducts
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get sales performance data for Sales Reports/Analytics with daily breakdown
        /// </summary>
        [HttpGet]
        [Route("Sales/GetSalesPerformance")]
        public async Task<IActionResult> GetSalesPerformance(int days = 30)
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var startDate = DateTime.UtcNow.Date.AddDays(-days);
                var transactions = await _context.SaleTransactions
                    .Where(st => st.TransactionDate >= startDate && st.Status != "Cancelled")
                    .ToListAsync();

                var totalSales = transactions.Sum(st => st.TotalAmount);
                var totalOrders = transactions.Count;
                var completedOrders = transactions.Count(st => st.Status == "Completed");
                var averageOrderValue = totalOrders > 0 ? transactions.Average(st => st.TotalAmount) : 0;
                var averageDailySales = days > 0 ? totalSales / days : 0;

                // Build daily breakdown for charts
                var dailyBreakdown = Enumerable.Range(0, days)
                    .Select(offset => startDate.AddDays(offset))
                    .Select(date => new
                    {
                        date = date,
                        totalSales = transactions.Where(st => st.TransactionDate.Date == date).Sum(st => st.TotalAmount),
                        orderCount = transactions.Count(st => st.TransactionDate.Date == date),
                        completedOrders = transactions.Count(st => st.TransactionDate.Date == date && st.Status == "Completed")
                    })
                    .ToList();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        totalSales = totalSales,
                        totalOrders = totalOrders,
                        completedOrders = completedOrders,
                        averageOrderValue = averageOrderValue,
                        averageDailySales = averageDailySales,
                        dailyBreakdown = dailyBreakdown
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Process a new sale transaction - deducts from inventory and records the sale
        /// </summary>
        [HttpPost]
        [Route("Sales/ProcessSale")]
        public async Task<IActionResult> ProcessSale([FromBody] ProcessSaleRequestDto request)
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var userIdStr = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId) || userId == 0)
                {
                    return Json(new { success = false, message = "User not authenticated" });
                }

                if (request.Items == null || request.Items.Count == 0)
                {
                    return Json(new { success = false, message = "No items in cart" });
                }

                // Generate unique transaction number
                var transactionNumber = $"TXN-{DateTime.UtcNow:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";

                // Calculate totals
                decimal subtotal = 0;
                var saleItems = new List<SaleItem>();

                // Validate and prepare items
                foreach (var item in request.Items)
                {
                    var inventory = await _context.Inventories
                        .Include(i => i.ProductItem)
                        .FirstOrDefaultAsync(i => i.Inventory_Id == item.InventoryId);

                    if (inventory == null)
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = $"Product not found in inventory" });
                    }

                    if (inventory.CurrentQuantity < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = $"Insufficient stock for {inventory.ProductItem?.ProdName}. Available: {inventory.CurrentQuantity}" });
                    }

                    var itemTotal = item.Price * item.Quantity;
                    subtotal += itemTotal;

                    saleItems.Add(new SaleItem
                    {
                        Inventory_Id = inventory.Inventory_Id,
                        ProductName = inventory.ProductItem?.ProdName ?? item.Name,
                        Category = inventory.ProductItem?.Category ?? "",
                        Quantity = item.Quantity,
                        UnitPrice = item.Price,
                        TotalPrice = itemTotal
                    });

                    // Deduct from inventory
                    inventory.CurrentQuantity -= item.Quantity;
                    inventory.LastUpdatedAt = DateTime.UtcNow;

                    // Create stock transaction record for tracking
                    var stockTransaction = new StockTransaction
                    {
                        Inventory_Id = inventory.Inventory_Id,
                        User_Id = userId,
                        TransactionType = "OUT",
                        Quantity = item.Quantity,
                        Reason = $"Sale - {transactionNumber}",
                        TransactionDate = DateTime.UtcNow
                    };
                    _context.StockTransactions.Add(stockTransaction);
                }

                // Calculate tax (12% VAT)
                decimal taxAmount = subtotal * 0.12m;
                decimal totalAmount = subtotal + taxAmount;
                decimal changeAmount = request.AmountTendered - totalAmount;

                if (request.AmountTendered < totalAmount)
                {
                    await transaction.RollbackAsync();
                    return Json(new { success = false, message = "Amount tendered is less than total amount" });
                }

                // Create sale transaction
                var saleTransaction = new SaleTransaction
                {
                    TransactionNumber = transactionNumber,
                    CustomerName = request.CustomerName ?? "Walk-in Customer",
                    CustomerContact = request.CustomerContact ?? "",
                    PaymentMethod = request.PaymentMethod ?? "cash",
                    Subtotal = subtotal,
                    TaxAmount = taxAmount,
                    TotalAmount = totalAmount,
                    AmountTendered = request.AmountTendered,
                    ChangeAmount = changeAmount,
                    TransactionDate = DateTime.UtcNow,
                    User_Id = userId,
                    Status = "Completed",
                    Notes = ""
                };

                _context.SaleTransactions.Add(saleTransaction);
                await _context.SaveChangesAsync();

                // Add sale items with the transaction ID
                foreach (var saleItem in saleItems)
                {
                    saleItem.SaleTransaction_Id = saleTransaction.SaleTransaction_Id;
                    _context.SaleItems.Add(saleItem);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new 
                { 
                    success = true, 
                    message = "Sale completed successfully",
                    data = new
                    {
                        transactionNumber = transactionNumber,
                        subtotal = subtotal,
                        taxAmount = taxAmount,
                        totalAmount = totalAmount,
                        amountTendered = request.AmountTendered,
                        changeAmount = changeAmount,
                        itemCount = saleItems.Count
                    }
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                return Json(new { success = false, message = $"Error processing sale: {innerMessage}" });
            }
        }

        /// <summary>
        /// Get all sale transactions with optional filtering
        /// </summary>
        [HttpGet]
        [Route("Sales/GetSaleTransactions")]
        public async Task<IActionResult> GetSaleTransactions(int pageNumber = 1, int pageSize = 20, string searchTerm = "", string dateFrom = "", string dateTo = "", string status = "")
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var query = _context.SaleTransactions
                    .Include(st => st.SaleItems)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(st => st.TransactionNumber.Contains(searchTerm) || 
                                              st.CustomerName.Contains(searchTerm));
                }

                // Filter by date range
                if (!string.IsNullOrEmpty(dateFrom) && DateTime.TryParse(dateFrom, out DateTime fromDate))
                {
                    query = query.Where(st => st.TransactionDate >= fromDate);
                }

                if (!string.IsNullOrEmpty(dateTo) && DateTime.TryParse(dateTo, out DateTime toDate))
                {
                    // Include the entire end date
                    toDate = toDate.AddDays(1);
                    query = query.Where(st => st.TransactionDate < toDate);
                }

                // Filter by status
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(st => st.Status.ToLower() == status.ToLower());
                }

                var totalCount = await query.CountAsync();
                var transactions = await query
                    .OrderByDescending(st => st.TransactionDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(st => new
                    {
                        st.SaleTransaction_Id,
                        st.TransactionNumber,
                        st.CustomerName,
                        st.CustomerContact,
                        st.PaymentMethod,
                        st.Subtotal,
                        st.TaxAmount,
                        st.TotalAmount,
                        st.AmountTendered,
                        st.ChangeAmount,
                        st.TransactionDate,
                        st.Status,
                        ItemCount = st.SaleItems.Count,
                        Items = st.SaleItems.Select(si => new
                        {
                            si.ProductName,
                            si.Category,
                            si.Quantity,
                            si.UnitPrice,
                            si.TotalPrice
                        })
                    })
                    .ToListAsync();

                return Json(new 
                { 
                    success = true, 
                    data = transactions,
                    totalCount = totalCount,
                    pageNumber = pageNumber,
                    pageSize = pageSize,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get all sale returns with optional filtering
        /// </summary>
        [HttpGet]
        [Route("Sales/GetReturns")]
        public async Task<IActionResult> GetReturns(string type = "", string status = "", string dateFrom = "", string dateTo = "")
        {
            try
            {
                var query = _context.SaleReturns.AsQueryable();

                if (!string.IsNullOrEmpty(type))
                    query = query.Where(r => r.ReturnType == type);

                if (!string.IsNullOrEmpty(status))
                    query = query.Where(r => r.Status == status);

                if (!string.IsNullOrEmpty(dateFrom) && DateTime.TryParse(dateFrom, out DateTime fromDate))
                    query = query.Where(r => r.CreatedAt >= fromDate);

                if (!string.IsNullOrEmpty(dateTo) && DateTime.TryParse(dateTo, out DateTime toDate))
                    query = query.Where(r => r.CreatedAt < toDate.AddDays(1));

                var returns = await query
                    .OrderByDescending(r => r.CreatedAt)
                    .Select(r => new
                    {
                        r.SaleReturn_Id,
                        r.ReturnNumber,
                        r.ReceiptNumber,
                        r.CustomerName,
                        r.ReturnType,
                        r.Reason,
                        r.Amount,
                        r.Status,
                        r.Remarks,
                        r.CreatedAt,
                        r.ProcessedAt
                    })
                    .ToListAsync();

                var totalReturns = returns.Count;
                var totalRefunded = returns.Where(r => r.Status == "completed").Sum(r => r.Amount);
                var pendingCount = returns.Count(r => r.Status == "pending");

                return Json(new
                {
                    success = true,
                    data = returns,
                    summary = new { totalReturns, totalRefunded, pendingCount }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Submit a new return request
        /// </summary>
        [HttpPost]
        [Route("Sales/CreateReturn")]
        public async Task<IActionResult> CreateReturn([FromBody] CreateReturnRequestDto request)
        {
            try
            {
                var userIdStr = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
                    return Json(new { success = false, message = "User not authenticated" });

                var returnNumber = $"RTN-{DateTime.UtcNow:yyyyMMddHHmmss}-{new Random().Next(100, 999)}";

                var saleReturn = new SaleReturn
                {
                    ReturnNumber = returnNumber,
                    ReceiptNumber = request.ReceiptNumber,
                    CustomerName = request.CustomerName,
                    ReturnType = request.ReturnType,
                    Reason = request.Reason,
                    Amount = request.Amount,
                    Status = "pending",
                    Remarks = request.Remarks,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                _context.SaleReturns.Add(saleReturn);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Return request submitted successfully", data = new { saleReturn.ReturnNumber } });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Approve a return request
        /// </summary>
        [HttpPut]
        [Route("Sales/ApproveReturn/{id}")]
        public async Task<IActionResult> ApproveReturn(int id)
        {
            try
            {
                var userIdStr = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
                    return Json(new { success = false, message = "User not authenticated" });

                var saleReturn = await _context.SaleReturns.FindAsync(id);
                if (saleReturn == null)
                    return Json(new { success = false, message = "Return not found" });

                if (saleReturn.Status != "pending")
                    return Json(new { success = false, message = "Only pending returns can be approved" });

                saleReturn.Status = "approved";
                saleReturn.ProcessedAt = DateTime.UtcNow;
                saleReturn.ProcessedBy = userId;

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = $"Return {saleReturn.ReturnNumber} has been approved" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Reject a return request
        /// </summary>
        [HttpPut]
        [Route("Sales/RejectReturn/{id}")]
        public async Task<IActionResult> RejectReturn(int id)
        {
            try
            {
                var userIdStr = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
                    return Json(new { success = false, message = "User not authenticated" });

                var saleReturn = await _context.SaleReturns.FindAsync(id);
                if (saleReturn == null)
                    return Json(new { success = false, message = "Return not found" });

                if (saleReturn.Status != "pending")
                    return Json(new { success = false, message = "Only pending returns can be rejected" });

                saleReturn.Status = "rejected";
                saleReturn.ProcessedAt = DateTime.UtcNow;
                saleReturn.ProcessedBy = userId;

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = $"Return {saleReturn.ReturnNumber} has been rejected" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Process refund for an approved return (marks it as completed)
        /// </summary>
        [HttpPut]
        [Route("Sales/ProcessReturnRefund/{id}")]
        public async Task<IActionResult> ProcessReturnRefund(int id)
        {
            try
            {
                var userIdStr = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
                    return Json(new { success = false, message = "User not authenticated" });

                var saleReturn = await _context.SaleReturns.FindAsync(id);
                if (saleReturn == null)
                    return Json(new { success = false, message = "Return not found" });

                if (saleReturn.Status != "approved")
                    return Json(new { success = false, message = "Only approved returns can be processed" });

                saleReturn.Status = "completed";
                saleReturn.ProcessedAt = DateTime.UtcNow;
                saleReturn.ProcessedBy = userId;

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = $"Refund for {saleReturn.ReturnNumber} has been processed" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get summary statistics for the InvoicesReceipts page
        /// </summary>
        [HttpGet]
        [Route("Sales/GetInvoiceStats")]
        public async Task<IActionResult> GetInvoiceStats()
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var transactions = await _context.SaleTransactions.ToListAsync();
                return Json(new
                {
                    success = true,
                    data = new
                    {
                        totalDocuments = transactions.Count,
                        totalRevenue = transactions.Where(t => t.Status == "Completed").Sum(t => t.TotalAmount),
                        completed = transactions.Count(t => t.Status == "Completed"),
                        refunded = transactions.Count(t => t.Status == "Refunded")
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get a single sale transaction by ID with full item details
        /// </summary>
        [HttpGet]
        [Route("Sales/GetTransactionById/{id}")]
        public async Task<IActionResult> GetTransactionById(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole")?.ToLower();
            if (string.IsNullOrEmpty(userRole) || (userRole != "sales" && userRole != "admin"))
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var transaction = await _context.SaleTransactions
                    .Include(st => st.SaleItems)
                    .Where(st => st.SaleTransaction_Id == id)
                    .Select(st => new
                    {
                        st.SaleTransaction_Id,
                        st.TransactionNumber,
                        st.CustomerName,
                        st.CustomerContact,
                        st.PaymentMethod,
                        st.Subtotal,
                        st.TaxAmount,
                        st.TotalAmount,
                        st.AmountTendered,
                        st.ChangeAmount,
                        st.TransactionDate,
                        st.Status,
                        st.Notes,
                        Items = st.SaleItems.Select(si => new
                        {
                            si.ProductName,
                            si.Category,
                            si.Quantity,
                            si.UnitPrice,
                            si.TotalPrice
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (transaction == null)
                    return Json(new { success = false, message = "Transaction not found" });

                return Json(new { success = true, data = transaction });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    // Request model for processing sales
    public class ProcessSaleRequest
    {
        public string CustomerName { get; set; }
        public string CustomerContact { get; set; }
        public string PaymentMethod { get; set; }
        public decimal AmountTendered { get; set; }
        public List<ProcessSaleItem> Items { get; set; }
    }

    public class ProcessSaleItem
    {
        public int Id { get; set; }
        public int InventoryId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateReturnRequestDto
    {
        public string ReceiptNumber { get; set; }
        public string CustomerName { get; set; }
        public string ReturnType { get; set; }
        public string Reason { get; set; }
        public decimal Amount { get; set; }
        public string? Remarks { get; set; }
    }
}
