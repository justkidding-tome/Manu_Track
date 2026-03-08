using Manu_Track.Models;
using Manu_Track.Models.DTOs;
using Manu_Track.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Manu_Track.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDBContext _context;

        public AdminController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            // Check if user is authenticated and has admin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var dashboardData = new Dictionary<string, object>();
            var now = DateTime.UtcNow;
            var todayStart = now.Date;
            var todayEnd = todayStart.AddDays(1);
            var lastWeekStart = now.AddDays(-7);
            var previousWeekStart = now.AddDays(-14);
            
            // Get inventory stats
            var totalInventory = _context.Inventories.Any() ? _context.Inventories.Sum(i => i.CurrentQuantity) : 0;
            var totalProducts = _context.Inventories.Count();
            var lowStockItems = _context.Inventories.Where(i => i.CurrentQuantity <= i.MinimumQuantity).Count();
            var adequateStock = _context.Inventories.Where(i => i.CurrentQuantity > i.MinimumQuantity).Count();
            
            // Get production stats
            var activeOrders = _context.ProductOrders.Where(p => p.CompletedAt == null && !p.IsArchived).Count();
            var completedOrders = _context.ProductOrders.Where(p => p.CompletedAt != null).Count();
            var totalOrders = activeOrders + completedOrders;
            
            // Get sales stats with trends
            var totalRevenue = _context.ProductOrders.Any() ? _context.ProductOrders.Sum(p => p.Sales) : 0;
            var todayRevenue = _context.ProductOrders
                .Where(p => p.CreatedAt >= todayStart && p.CreatedAt < todayEnd)
                .Sum(p => (decimal?)p.Sales) ?? 0;
            
            // Calculate trends (current week vs previous week)
            var thisWeekRevenue = _context.ProductOrders
                .Where(p => p.CreatedAt >= lastWeekStart)
                .Sum(p => (decimal?)p.Sales) ?? 0;
            var previousWeekRevenue = _context.ProductOrders
                .Where(p => p.CreatedAt >= previousWeekStart && p.CreatedAt < lastWeekStart)
                .Sum(p => (decimal?)p.Sales) ?? 0;
            var revenueTrend = previousWeekRevenue > 0 
                ? Math.Round(((thisWeekRevenue - previousWeekRevenue) / previousWeekRevenue) * 100, 1) 
                : 0;
            
            // Get pending requests count (low stock alerts + open issues)
            var pendingRequests = _context.ProductIssues.Count(pi => pi.Status == "Open") +
                                  _context.Inventories.Count(i => i.CurrentQuantity <= i.MinimumQuantity);
            
            // Calculate system status
            var systemStatus = CalculateSystemStatus(lowStockItems, activeOrders, totalOrders);
            
            dashboardData["TotalInventory"] = totalInventory;
            dashboardData["TotalProducts"] = totalProducts;
            dashboardData["LowStockItems"] = lowStockItems;
            dashboardData["AdequateStock"] = adequateStock;
            dashboardData["ActiveOrders"] = activeOrders;
            dashboardData["CompletedOrders"] = completedOrders;
            dashboardData["TotalRevenue"] = totalRevenue;
            dashboardData["TodayRevenue"] = todayRevenue;
            dashboardData["RevenueTrend"] = revenueTrend;
            dashboardData["PendingRequests"] = pendingRequests;
            dashboardData["SystemStatus"] = systemStatus;

            return View(dashboardData);
        }

        private string CalculateSystemStatus(int lowStockItems, int activeOrders, int totalOrders)
        {
            if (lowStockItems > 10) return "Critical";
            if (lowStockItems > 5) return "Warning";
            if (activeOrders > 0 && totalOrders > 0 && (activeOrders * 100 / totalOrders) > 80) return "Busy";
            return "Optimal";
        }

        [HttpGet]
        public IActionResult ProductionMonitoring()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var activeOrders = _context.ProductOrders
                .Where(p => p.CompletedAt == null && !p.IsArchived)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
            
            var completedOrders = _context.ProductOrders
                .Where(p => p.CompletedAt != null)
                .OrderByDescending(p => p.CompletedAt)
                .Take(10)
                .ToList();

            ViewBag.ActiveOrders = activeOrders;
            ViewBag.CompletedOrders = completedOrders;

            return View();
        }

        [HttpGet]
        public IActionResult SalesMonitoring()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var todayStart = DateTime.UtcNow.Date;
            var todayEnd = todayStart.AddDays(1);
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            
            // Get data from SaleTransactions (real sales)
            var todayRevenue = _context.SaleTransactions
                .Where(st => st.TransactionDate >= todayStart && st.TransactionDate < todayEnd && st.Status != "Cancelled")
                .Sum(st => (decimal?)st.TotalAmount) ?? 0;
            
            var thisWeekOrders = _context.SaleTransactions
                .Where(st => st.TransactionDate >= DateTime.UtcNow.AddDays(-7) && st.Status != "Cancelled")
                .Count();
            
            var avgOrderValue = _context.SaleTransactions.Any(st => st.Status != "Cancelled") 
                ? _context.SaleTransactions.Where(st => st.Status != "Cancelled").Average(st => st.TotalAmount) 
                : 0;
            
            var allTransactions = _context.SaleTransactions
                .Include(st => st.SaleItems)
                .Where(st => st.TransactionDate >= thirtyDaysAgo && st.Status != "Cancelled")
                .OrderByDescending(st => st.TransactionDate)
                .ToList();

            ViewBag.TodayRevenue = todayRevenue;
            ViewBag.ThisWeekOrders = thisWeekOrders;
            ViewBag.AvgOrderValue = avgOrderValue;
            ViewBag.AllOrders = allTransactions;

            return View();
        }

        [HttpGet]
        public IActionResult Reports()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult InventoryMonitoring()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var inventories = _context.Inventories
                .Include(i => i.ProductItem)
                .OrderByDescending(i => i.LastUpdatedAt)
                .ToList();

            return View(inventories);
        }

        [HttpGet]
        public IActionResult StockMonitoring()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var inventories = _context.Inventories
                .Include(i => i.ProductItem)
                .OrderBy(i => i.CurrentQuantity)
                .ToList();

            var recentTransactions = _context.StockTransactions
                .Include(st => st.Inventory)
                .Include(st => st.User)
                .OrderByDescending(st => st.TransactionDate)
                .Take(20)
                .ToList();

            ViewBag.Inventories = inventories;
            ViewBag.RecentTransactions = recentTransactions;

            return View();
        }

        [HttpGet]
        public IActionResult SalesManagement()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var todayStart = DateTime.UtcNow.Date;
            var todayEnd = todayStart.AddDays(1);
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
            
            // Get sales metrics from SaleTransactions
            var allTransactions = _context.SaleTransactions
                .Where(st => st.Status != "Cancelled")
                .ToList();
            
            var totalRevenue = allTransactions.Any() 
                ? allTransactions.Sum(st => st.TotalAmount) 
                : 0m;
            
            var totalOrders = allTransactions.Count;
            
            var thisMonthRevenue = allTransactions
                .Where(st => st.TransactionDate >= thirtyDaysAgo)
                .Sum(st => st.TotalAmount);
            
            var avgOrderValue = allTransactions.Any() 
                ? allTransactions.Average(st => st.TotalAmount) 
                : 0m;
            
            // Get recent sales transactions
            var recentSales = _context.SaleTransactions
                .Include(st => st.SaleItems)
                .Include(st => st.User)
                .Where(st => st.Status != "Cancelled")
                .OrderByDescending(st => st.TransactionDate)
                .Take(15)
                .ToList();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.ThisMonthRevenue = thisMonthRevenue;
            ViewBag.AvgOrderValue = avgOrderValue;
            ViewBag.RecentSales = recentSales;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ProductManagement()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var products = await _context.ProductItems.Where(p => !p.IsArchived).ToListAsync();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(string prodName, string unit, string category, decimal unitCost, string description)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                if (string.IsNullOrWhiteSpace(prodName) || string.IsNullOrWhiteSpace(category))
                {
                    TempData["Error"] = "Product name and category are required.";
                    return RedirectToAction("ProductManagement");
                }

                var productItem = new ProductItem
                {
                    ProdName = prodName,
                    Unit = unit,
                    Category = category,
                    UnitCost = unitCost,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.ProductItems.Add(productItem);
                await _context.SaveChangesAsync();

                // Automatically create an Inventory entry for the new product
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

                TempData["Success"] = $"Product '{prodName}' added successfully and linked to Stock In/Out module.";
                return RedirectToAction("ProductManagement");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error adding product: {ex.Message}";
                return RedirectToAction("ProductManagement");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(int id, string prodName, string unit, string category, decimal unitCost)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var product = await _context.ProductItems.FindAsync(id);
                if (product == null)
                {
                    TempData["Error"] = "Product not found.";
                    return RedirectToAction("ProductManagement");
                }

                product.ProdName = prodName;
                product.Unit = unit;
                product.Category = category;
                product.UnitCost = unitCost;
                product.UpdatedAt = DateTime.UtcNow;

                _context.ProductItems.Update(product);
                await _context.SaveChangesAsync();

                // Update related inventory category
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(i => i.ProductItem_Id == id);
                if (inventory != null)
                {
                    inventory.Category = category;
                    inventory.LastUpdatedAt = DateTime.UtcNow;
                    _context.Inventories.Update(inventory);
                    await _context.SaveChangesAsync();
                }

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
        public async Task<IActionResult> ArchiveProduct(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var product = await _context.ProductItems.FindAsync(id);
                if (product == null)
                {
                    TempData["Error"] = "Product not found.";
                    return RedirectToAction("ProductManagement");
                }

                var adminName = HttpContext.Session.GetString("UserFullName") ?? "Admin";

                product.IsArchived = true;
                product.ArchivedAt = DateTime.UtcNow;
                product.ArchivedBy = adminName;
                product.UpdatedAt = DateTime.UtcNow;

                _context.ProductItems.Update(product);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Product '{product.ProdName}' archived successfully.";
                return RedirectToAction("ProductManagement");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error archiving product: {ex.Message}";
                return RedirectToAction("ProductManagement");
            }
        }

        [HttpGet]
        [Route("Admin/GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var products = await _context.ProductItems.Where(p => !p.IsArchived).ToListAsync();
                return Json(new { success = true, data = products });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult ArchiveHistory()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpGet]
        [Route("Admin/GetArchivedProducts")]
        public async Task<IActionResult> GetArchivedProducts()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var archivedProducts = await _context.ProductItems
                    .Where(p => p.IsArchived)
                    .Include(p => p.Inventories)
                    .OrderByDescending(p => p.ArchivedAt)
                    .Select(p => new
                    {
                        p.ProductItem_Id,
                        p.ProdName,
                        p.Category,
                        p.UnitCost,
                        StockQuantity = p.Inventories.Any() ? p.Inventories.Sum(i => i.CurrentQuantity) : 0,
                        p.ArchivedAt,
                        p.ArchivedBy
                    })
                    .ToListAsync();

                return Json(new { success = true, data = archivedProducts });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RestoreProduct(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var product = await _context.ProductItems.FindAsync(id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Product not found." });
                }

                product.IsArchived = false;
                product.ArchivedAt = null;
                product.ArchivedBy = null;
                product.UpdatedAt = DateTime.UtcNow;

                _context.ProductItems.Update(product);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"Product '{product.ProdName}' restored successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error restoring product: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> PermanentDeleteProduct(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var product = await _context.ProductItems.FindAsync(id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Product not found." });
                }

                _context.ProductItems.Remove(product);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"Product '{product.ProdName}' permanently deleted." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error deleting product: {ex.Message}" });
            }
        }

        [HttpGet]
        public IActionResult StaffManagement()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            // Get all staff members (users with roles: manufacturer, inventory, or sales)
            var staffMembers = _context.Users
                .Where(u => u.Role.ToLower() == "manufacturer" || 
                            u.Role.ToLower() == "inventory" || 
                            u.Role.ToLower() == "sales")
                .OrderByDescending(u => u.CreatedAt)
                .ToList();

            return View(staffMembers);
        }

        [HttpPost]
        public async Task<IActionResult> AddStaff(string firstName, string lastName, string email, string password, string role)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || 
                    string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || 
                    string.IsNullOrWhiteSpace(role))
                {
                    TempData["Error"] = "All fields are required.";
                    return RedirectToAction("StaffManagement");
                }

                // Check if email already exists
                if (_context.Users.Any(u => u.Email == email))
                {
                    TempData["Error"] = "Email already exists.";
                    return RedirectToAction("StaffManagement");
                }

                // Validate role
                var validRoles = new[] { "manufacturer", "inventory", "sales" };
                if (!validRoles.Contains(role.ToLower()))
                {
                    TempData["Error"] = "Invalid role selected.";
                    return RedirectToAction("StaffManagement");
                }

                // Create new staff user
                var newStaff = new User
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    Password = password,
                    Role = role.ToLower(),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Hash the password
                newStaff.HashPassword();

                _context.Users.Add(newStaff);
                await _context.SaveChangesAsync();

                // Assign role to user if role exists
                var roleRecord = _context.Roles.FirstOrDefault(r => r.RoleName == role.ToLower());
                if (roleRecord != null)
                {
                    _context.UserRoles.Add(new UserRole
                    {
                        User_Id = newStaff.User_Id,
                        Role_Id = roleRecord.Role_Id,
                        CreatedAt = DateTime.UtcNow
                    });
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = $"Staff member '{firstName} {lastName}' added successfully.";
                return RedirectToAction("StaffManagement");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error adding staff member: {ex.Message}";
                return RedirectToAction("StaffManagement");
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditStaff(int id, string firstName, string lastName, string email, string role, bool isActive)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || 
                    string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(role))
                {
                    TempData["Error"] = "All fields are required.";
                    return RedirectToAction("StaffManagement");
                }

                // Find the staff member
                var staff = _context.Users.FirstOrDefault(u => u.User_Id == id);
                if (staff == null)
                {
                    TempData["Error"] = "Staff member not found.";
                    return RedirectToAction("StaffManagement");
                }

                // Check if email is already used by another user
                if (_context.Users.Any(u => u.Email == email && u.User_Id != id))
                {
                    TempData["Error"] = "Email already exists.";
                    return RedirectToAction("StaffManagement");
                }

                // Validate role
                var validRoles = new[] { "manufacturer", "inventory", "sales" };
                if (!validRoles.Contains(role.ToLower()))
                {
                    TempData["Error"] = "Invalid role selected.";
                    return RedirectToAction("StaffManagement");
                }

                // Update staff member
                staff.FirstName = firstName;
                staff.LastName = lastName;
                staff.Email = email;
                staff.Role = role.ToLower();
                staff.IsActive = isActive;
                staff.UpdatedAt = DateTime.UtcNow;

                _context.Users.Update(staff);
                await _context.SaveChangesAsync();

                // Update user's role assignment
                var currentUserRoles = _context.UserRoles.Where(ur => ur.User_Id == id).ToList();
                if (currentUserRoles.Any())
                {
                    _context.UserRoles.RemoveRange(currentUserRoles);
                }

                var newRole = _context.Roles.FirstOrDefault(r => r.RoleName == role.ToLower());
                if (newRole != null)
                {
                    _context.UserRoles.Add(new UserRole
                    {
                        User_Id = id,
                        Role_Id = newRole.Role_Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = $"Staff member '{firstName} {lastName}' updated successfully.";
                return RedirectToAction("StaffManagement");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating staff member: {ex.Message}";
                return RedirectToAction("StaffManagement");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStaff(int id)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var staff = _context.Users.FirstOrDefault(u => u.User_Id == id);
                if (staff == null)
                {
                    TempData["Error"] = "Staff member not found.";
                    return RedirectToAction("StaffManagement");
                }

                // Remove user roles
                var userRoles = _context.UserRoles.Where(ur => ur.User_Id == id).ToList();
                if (userRoles.Any())
                {
                    _context.UserRoles.RemoveRange(userRoles);
                }

                // Remove the staff member
                _context.Users.Remove(staff);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Staff member '{staff.FirstName} {staff.LastName}' deleted successfully.";
                return RedirectToAction("StaffManagement");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting staff member: {ex.Message}";
                return RedirectToAction("StaffManagement");
            }
        }

        [HttpGet]
        public IActionResult ReportsGeneration()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult InventoryOverview()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult Notifications()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult AuditLogs()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        /// <summary>
        /// Get real production monitoring metrics
        /// </summary>
        [HttpGet]
        [Route("Admin/GetProductionMetrics")]
        public async Task<IActionResult> GetProductionMetrics()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var now = DateTime.UtcNow;
                var completedOrdersQuery = _context.ProductOrders.Where(po => po.CompletedAt != null);
                var avgCompletion = await completedOrdersQuery.AnyAsync()
                    ? await completedOrdersQuery.AverageAsync(po => EF.Functions.DateDiffDay(po.CreatedAt, (DateTime)po.CompletedAt!))
                    : 0;
                
                var data = new ProductionMetricsDto
                {
                    TotalOrders = await _context.ProductOrders.CountAsync(),
                    CompletedOrders = await _context.ProductOrders
                        .CountAsync(po => po.CompletedAt != null),
                    PendingOrders = await _context.ProductOrders
                        .CountAsync(po => po.CompletedAt == null && !po.IsArchived),
                    DelayedOrders = await _context.ProductOrders
                        .CountAsync(po => po.DueDate < now && po.CompletedAt == null && !po.IsArchived),
                    TotalTasks = await _context.ProductTasks.CountAsync(),
                    CompletedTasks = await _context.ProductTasks
                        .CountAsync(pt => pt.Status == "Completed"),
                    ActiveTasks = await _context.ProductTasks
                        .CountAsync(pt => pt.Status == "In Progress"),
                    QualityIssues = await _context.ProductIssues
                        .CountAsync(pi => pi.Status == "Open"),
                    ResolvedIssues = await _context.ProductIssues
                         .CountAsync(pi => pi.Status == "Resolved"),
                    AverageCompletionTime = avgCompletion,
                    ProductionEfficiency = await CalculateProductionEfficiency()
                };

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get real sales monitoring metrics
        /// </summary>
        [HttpGet]
        [Route("Admin/GetSalesMetrics")]
        public async Task<IActionResult> GetSalesMetrics(int days = 30)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var startDate = DateTime.UtcNow.AddDays(-days);
                var saleCount = await _context.ProductOrders
                    .Where(po => po.CreatedAt >= startDate)
                    .CountAsync();
                var avgSale = saleCount > 0
                    ? await _context.ProductOrders
                        .Where(po => po.CreatedAt >= startDate)
                        .AverageAsync(po => po.Sales)
                    : 0m;
                
                var topProducts = await _context.ProductOrders
                    .Where(po => po.CreatedAt >= startDate)
                    .GroupBy(po => po.ProductName)
                    .Select(g => new TopProductDto { Product = g.Key, Count = g.Count(), Revenue = g.Sum(po => po.Sales) })
                    .OrderByDescending(x => x.Revenue)
                    .Take(5)
                    .ToListAsync();

                var ordersInRange = await _context.ProductOrders
                    .Where(po => po.CreatedAt >= startDate)
                    .ToListAsync();
                
                var dailyRevenue = ordersInRange
                    .GroupBy(po => po.CreatedAt.Date)
                    .Select(g => new DailyRevenueDto { Date = g.Key, Revenue = g.Sum(po => po.Sales), Orders = g.Count() })
                    .OrderBy(x => x.Date)
                    .ToList();

                var totalSales = saleCount > 0
                    ? await _context.ProductOrders
                        .Where(po => po.CreatedAt >= startDate)
                        .SumAsync(po => po.Sales)
                    : 0m;
                
                var data = new SalesMetricsDto
                {
                    TotalSales = totalSales,
                    TotalOrders = saleCount,
                    CompletedOrders = await _context.ProductOrders
                        .CountAsync(po => po.CompletedAt != null && po.CreatedAt >= startDate),
                    AverageSaleValue = avgSale,
                    TopProducts = topProducts,
                    DailyRevenue = dailyRevenue
                };

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get real inventory monitoring metrics
        /// </summary>
        [HttpGet]
        [Route("Admin/GetInventoryMetrics")]
        public async Task<IActionResult> GetInventoryMetrics()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var lowStockItems = await _context.Inventories
                    .Where(i => i.CurrentQuantity <= i.MinimumQuantity)
                    .Select(i => new LowStockItemDto
                    {
                        ItemId = i.Inventory_Id,
                        ProductName = i.ProductItem.ProdName,
                        CurrentQuantity = i.CurrentQuantity,
                        MinimumQuantity = i.MinimumQuantity,
                        Status = i.CurrentQuantity == 0 ? "Out of Stock" : "Low Stock"
                    })
                    .ToListAsync();

                var data = new InventoryMetricsDto
                {
                    TotalInventoryValue = await _context.Inventories
                        .SumAsync(i => i.CurrentQuantity),
                    LowStockItems = lowStockItems.Count,
                    OutOfStockItems = lowStockItems.Count(x => x.CurrentQuantity == 0),
                    InventoryHealth = 100 - (lowStockItems.Count * 5),
                    LowStockDetails = lowStockItems
                };

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Helper method to calculate production efficiency percentage
        /// </summary>
        private async Task<double> CalculateProductionEfficiency()
        {
            var totalTasks = await _context.ProductTasks.CountAsync();
            if (totalTasks == 0) return 0;

            var completedTasks = await _context.ProductTasks
                .CountAsync(pt => pt.Status == "Completed");

            return Math.Round((completedTasks * 100.0) / totalTasks, 2);
        }

        /// <summary>
        /// Get dashboard data for AJAX refresh with date filtering
        /// </summary>
        [HttpGet]
        [Route("Admin/GetDashboardData")]
        public async Task<IActionResult> GetDashboardData(int days = 7)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var now = DateTime.UtcNow;
                var startDate = now.AddDays(-days);
                var previousPeriodStart = now.AddDays(-days * 2);
                var todayStart = now.Date;

                var currentRevenue = await _context.ProductOrders
                    .Where(p => p.CreatedAt >= startDate)
                    .SumAsync(p => (decimal?)p.Sales) ?? 0;
                var previousRevenue = await _context.ProductOrders
                    .Where(p => p.CreatedAt >= previousPeriodStart && p.CreatedAt < startDate)
                    .SumAsync(p => (decimal?)p.Sales) ?? 0;

                var currentOrders = await _context.ProductOrders
                    .CountAsync(p => p.CreatedAt >= startDate);
                var previousOrders = await _context.ProductOrders
                    .CountAsync(p => p.CreatedAt >= previousPeriodStart && p.CreatedAt < startDate);

                var data = new
                {
                    totalInventory = await _context.Inventories.SumAsync(i => i.CurrentQuantity),
                    totalProducts = await _context.Inventories.CountAsync(),
                    lowStockItems = await _context.Inventories.CountAsync(i => i.CurrentQuantity <= i.MinimumQuantity),
                    activeOrders = await _context.ProductOrders.CountAsync(p => p.CompletedAt == null && !p.IsArchived),
                    completedOrders = await _context.ProductOrders.CountAsync(p => p.CompletedAt != null),
                    totalRevenue = currentRevenue,
                    todayRevenue = await _context.ProductOrders
                        .Where(p => p.CreatedAt >= todayStart)
                        .SumAsync(p => (decimal?)p.Sales) ?? 0,
                    revenueTrend = previousRevenue > 0 
                        ? Math.Round(((currentRevenue - previousRevenue) / previousRevenue) * 100, 1) 
                        : 0,
                    ordersTrend = previousOrders > 0 
                        ? Math.Round(((currentOrders - previousOrders) / (double)previousOrders) * 100, 1) 
                        : 0,
                    pendingRequests = await _context.ProductIssues.CountAsync(pi => pi.Status == "Open") +
                                      await _context.Inventories.CountAsync(i => i.CurrentQuantity <= i.MinimumQuantity)
                };

                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get pending requests for notifications modal
        /// </summary>
        [HttpGet]
        [Route("Admin/GetPendingRequests")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var requests = new List<object>();

                var openIssues = await _context.ProductIssues
                    .Where(pi => pi.Status == "Open")
                    .OrderByDescending(pi => pi.ReportedAt)
                    .Take(5)
                    .Select(pi => new
                    {
                        id = pi.ProductIssue_Id,
                        type = "Issue",
                        title = "Product Issue",
                        description = pi.Description,
                        createdAt = pi.ReportedAt
                    })
                    .ToListAsync();

                var lowStockAlerts = await _context.Inventories
                    .Include(i => i.ProductItem)
                    .Where(i => i.CurrentQuantity <= i.MinimumQuantity)
                    .OrderBy(i => i.CurrentQuantity)
                    .Take(5)
                    .Select(i => new
                    {
                        id = i.Inventory_Id,
                        type = "LowStock",
                        title = i.ProductItem.ProdName,
                        description = $"Current: {i.CurrentQuantity} / Min: {i.MinimumQuantity}",
                        createdAt = i.LastUpdatedAt
                    })
                    .ToListAsync();

                requests.AddRange(openIssues.Cast<object>());
                requests.AddRange(lowStockAlerts.Cast<object>());

                return Json(new { success = true, data = requests, count = requests.Count });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Export production data to CSV
        /// </summary>
        [HttpGet]
        [Route("Admin/ExportProductionData")]
        public async Task<IActionResult> ExportProductionData()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized();
            }

            var orders = await _context.ProductOrders
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Order ID,Order Number,Product Name,Quantity,Status,Due Date,Created At,Completed At,Sales");

            foreach (var order in orders)
            {
                var status = order.CompletedAt.HasValue ? "Completed" : (order.IsArchived ? "Archived" : "In Progress");
                csv.AppendLine($"{order.ProdOrder_Id},{order.OrderNumber},{EscapeCsv(order.ProductName)},{order.Quantity},{status},{order.DueDate:yyyy-MM-dd},{order.CreatedAt:yyyy-MM-dd},{order.CompletedAt?.ToString("yyyy-MM-dd") ?? "N/A"},{order.Sales:F2}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"production_data_{DateTime.UtcNow:yyyyMMdd}.csv");
        }

        /// <summary>
        /// Export sales data to CSV from SaleTransactions
        /// </summary>
        [HttpGet]
        [Route("Admin/ExportSalesData")]
        public async Task<IActionResult> ExportSalesData(int days = 30)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized();
            }

            var startDate = DateTime.UtcNow.AddDays(-days);
            var transactions = await _context.SaleTransactions
                .Include(st => st.SaleItems)
                .Include(st => st.User)
                .Where(st => st.TransactionDate >= startDate)
                .OrderByDescending(st => st.TransactionDate)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Transaction #,Customer,Items Count,Subtotal,Tax,Total Amount,Payment Method,Status,Date,Processed By");

            foreach (var txn in transactions)
            {
                var itemCount = txn.SaleItems?.Count ?? 0;
                var processedBy = txn.User != null ? $"{txn.User.FirstName} {txn.User.LastName}" : "N/A";
                csv.AppendLine($"{txn.TransactionNumber},{EscapeCsv(txn.CustomerName)},{itemCount},{txn.Subtotal:F2},{txn.TaxAmount:F2},{txn.TotalAmount:F2},{txn.PaymentMethod},{txn.Status},{txn.TransactionDate:yyyy-MM-dd HH:mm},{EscapeCsv(processedBy)}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"sales_data_{DateTime.UtcNow:yyyyMMdd}.csv");
        }

        /// <summary>
        /// Export stock data to CSV
        /// </summary>
        [HttpGet]
        [Route("Admin/ExportStockData")]
        public async Task<IActionResult> ExportStockData()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized();
            }

            var inventories = await _context.Inventories
                .Include(i => i.ProductItem)
                .OrderBy(i => i.CurrentQuantity)
                .ToListAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Product Name,Current Stock,Minimum Level,Status,Category,Last Updated");

            foreach (var inv in inventories)
            {
                var status = inv.CurrentQuantity <= inv.MinimumQuantity ? "Low Stock" : "Adequate";
                csv.AppendLine($"{EscapeCsv(inv.ProductItem?.ProdName ?? "Unknown")},{inv.CurrentQuantity},{inv.MinimumQuantity},{status},{EscapeCsv(inv.Category)},{inv.LastUpdatedAt:yyyy-MM-dd}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"stock_data_{DateTime.UtcNow:yyyyMMdd}.csv");
        }

        /// <summary>
        /// Get sales data with real trend calculations from SaleTransactions
        /// </summary>
        [HttpGet]
        [Route("Admin/GetSalesDataWithTrends")]
        public async Task<IActionResult> GetSalesDataWithTrends()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "admin")
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var now = DateTime.UtcNow;
                var todayStart = now.Date;
                var yesterdayStart = todayStart.AddDays(-1);
                var thisWeekStart = now.AddDays(-7);
                var lastWeekStart = now.AddDays(-14);

                // Get data from SaleTransactions (real sales data)
                var todayRevenue = await _context.SaleTransactions
                    .Where(st => st.TransactionDate >= todayStart && st.Status != "Cancelled")
                    .SumAsync(st => (decimal?)st.TotalAmount) ?? 0;
                var yesterdayRevenue = await _context.SaleTransactions
                    .Where(st => st.TransactionDate >= yesterdayStart && st.TransactionDate < todayStart && st.Status != "Cancelled")
                    .SumAsync(st => (decimal?)st.TotalAmount) ?? 0;
                var todayTrend = yesterdayRevenue > 0 
                    ? Math.Round(((todayRevenue - yesterdayRevenue) / yesterdayRevenue) * 100, 1) 
                    : 0;

                var thisWeekOrders = await _context.SaleTransactions
                    .CountAsync(st => st.TransactionDate >= thisWeekStart && st.Status != "Cancelled");
                var lastWeekOrders = await _context.SaleTransactions
                    .CountAsync(st => st.TransactionDate >= lastWeekStart && st.TransactionDate < thisWeekStart && st.Status != "Cancelled");
                var ordersTrend = lastWeekOrders > 0 
                    ? Math.Round(((thisWeekOrders - lastWeekOrders) / (double)lastWeekOrders) * 100, 1) 
                    : 0;

                var thisWeekAvg = thisWeekOrders > 0 
                    ? await _context.SaleTransactions
                        .Where(st => st.TransactionDate >= thisWeekStart && st.Status != "Cancelled")
                        .AverageAsync(st => st.TotalAmount) 
                    : 0;
                var lastWeekAvg = lastWeekOrders > 0 
                    ? await _context.SaleTransactions
                        .Where(st => st.TransactionDate >= lastWeekStart && st.TransactionDate < thisWeekStart && st.Status != "Cancelled")
                        .AverageAsync(st => st.TotalAmount) 
                    : 0;
                var avgTrend = lastWeekAvg > 0 
                    ? Math.Round(((thisWeekAvg - lastWeekAvg) / lastWeekAvg) * 100, 1) 
                    : 0;

                var data = new
                {
                    todayRevenue,
                    todayTrend,
                    thisWeekOrders,
                    ordersTrend,
                    avgOrderValue = thisWeekAvg,
                    avgTrend,
                    totalOrders = await _context.SaleTransactions.CountAsync(st => st.TransactionDate >= now.AddDays(-30) && st.Status != "Cancelled")
                };

                return Json(new { success = true, data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }
    }
}
