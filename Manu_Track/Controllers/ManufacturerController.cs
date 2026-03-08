using Manu_Track.Models;
using Manu_Track.Models.DTOs;
using Manu_Track.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Controllers
{
    public class ManufacturerController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly IProductionActivityLogService _activityLogService;
        private readonly ILogger<ManufacturerController> _logger;

        public ManufacturerController(
            ApplicationDBContext context,
            IProductionActivityLogService activityLogService,
            ILogger<ManufacturerController> logger)
        {
            _context = context;
            _activityLogService = activityLogService;
            _logger = logger;
        }

        private bool IsManufacturerAuthorized()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            return !string.IsNullOrEmpty(userRole) && userRole.ToLower() == "manufacturer";
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult ProductionOrders()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult ProductManagement()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult QualityCheck()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult ActivityLog()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult BillOfMaterials()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult BOMManagement()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult ArchiveHistory()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult RawMaterials()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public IActionResult ProductionActivityLogs()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // ===== PRODUCTION ACTIVITY LOG API ENDPOINTS =====

        [HttpGet]
        public async Task<IActionResult> GetActivityLogs(
            DateTime? startDate,
            DateTime? endDate,
            string? category,
            string? searchTerm)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized();

            try
            {
                var logs = await _activityLogService.GetFilteredLogsAsync(
                    startDate, endDate, category, searchTerm);
                return Json(new { success = true, data = logs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetRecentLogs(int count = 10)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized();

            try
            {
                var logs = await _activityLogService.GetRecentLogsAsync(count);
                return Json(new { success = true, data = logs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLogDetails(int logId)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized();

            try
            {
                var logDetails = await _activityLogService.GetLogDetailsAsync(logId);
                if (logDetails == null)
                    return NotFound();

                return Json(new { success = true, data = logDetails });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLogStatistics()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized();

            try
            {
                var stats = await _activityLogService.GetLogStatisticsAsync(
                    DateTime.UtcNow.AddHours(-24));
                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportLogsToCSV(
            DateTime? startDate,
            DateTime? endDate,
            string? category)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized();

            try
            {
                var csv = await _activityLogService.ExportToCsvAsync(
                    startDate, endDate, category);
                return File(csv, "text/csv", 
                    $"production_activity_logs_{DateTime.Now:yyyyMMdd}.csv");
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult Reports()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // ============== PHASE 2: MANUFACTURING INTEGRATION APIS ==============

        [HttpGet]
        [Route("Manufacturer/GetAssignedOrders")]
        public async Task<IActionResult> GetAssignedOrders()
        {
            if (!IsManufacturerAuthorized())
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                var orders = await _context.ProductOrders
                    .Where(po => !po.IsArchived && po.CompletedAt == null)
                    .OrderByDescending(po => po.CreatedAt)
                    .Select(po => new
                    {
                        OrderId = po.ProdOrder_Id,
                        OrderNumber = po.OrderNumber,
                        ProductName = po.ProductName,
                        Quantity = po.Quantity,
                        DueDate = po.DueDate,
                        CreatedAt = po.CreatedAt,
                        TaskCount = po.ProductTasks.Count,
                        CompletedTasks = po.ProductTasks.Count(pt => pt.Status == "Completed"),
                        Progress = po.ProductTasks.Count > 0
                            ? (po.ProductTasks.Count(pt => pt.Status == "Completed") * 100 / po.ProductTasks.Count)
                            : 0,
                        Status = po.CompletedAt.HasValue ? "Completed" : "Pending"
                    })
                    .ToListAsync();

                return Json(new { success = true, data = orders });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/CreateTaskForOrder")]
        public async Task<IActionResult> CreateTaskForOrder([FromBody] CreateTaskRequestDto request)
        {
            if (!IsManufacturerAuthorized())
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                if (request?.OrderId <= 0)
                    return Json(new { success = false, message = "Invalid order ID" });

                var order = await _context.ProductOrders.FindAsync(request.OrderId);
                if (order == null)
                    return Json(new { success = false, message = "Order not found" });

                var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
                if (userId == 0)
                    return Json(new { success = false, message = "User not authenticated" });

                var task = new ProductTask
                {
                    ProductOrder_Id = order.ProdOrder_Id,
                    User_Id = userId,
                    TaskName = request.TaskName ?? $"Manufacturing: {order.ProductName}",
                    EstimatedDurationMinutes = request.EstimatedMinutes ?? 480,
                    Status = "Pending",
                    ProgressPercentage = 0,
                    CreatedAt = DateTime.UtcNow
                };

                _context.ProductTasks.Add(task);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Task created successfully", data = task });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/StartTask")]
        public async Task<IActionResult> StartTask([FromBody] int taskId)
        {
            if (!IsManufacturerAuthorized())
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                if (taskId <= 0)
                    return Json(new { success = false, message = "Invalid task ID" });

                var task = await _context.ProductTasks.FindAsync(taskId);
                if (task == null)
                    return Json(new { success = false, message = "Task not found" });

                if (task.Status == "Completed")
                    return Json(new { success = false, message = "Cannot start a completed task" });

                task.Status = "In Progress";
                task.StartedAt = DateTime.UtcNow;
                task.ProgressPercentage = 0;

                _context.ProductTasks.Update(task);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Task started successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/UpdateTaskProgress")]
        public async Task<IActionResult> UpdateTaskProgress([FromBody] UpdateProgressRequestDto request)
        {
            if (!IsManufacturerAuthorized())
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                if (request?.TaskId <= 0)
                    return Json(new { success = false, message = "Invalid task ID" });

                if (request.ProgressPercentage < 0 || request.ProgressPercentage > 100)
                    return Json(new { success = false, message = "Progress must be between 0 and 100" });

                var task = await _context.ProductTasks.FindAsync(request.TaskId);
                if (task == null)
                    return Json(new { success = false, message = "Task not found" });

                if (task.Status == "Completed")
                    return Json(new { success = false, message = "Cannot update a completed task" });

                task.ProgressPercentage = request.ProgressPercentage;

                _context.ProductTasks.Update(task);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Progress updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/CompleteTask")]
        public async Task<IActionResult> CompleteTask([FromBody] int taskId)
        {
            if (!IsManufacturerAuthorized())
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                if (taskId <= 0)
                    return Json(new { success = false, message = "Invalid task ID" });

                var task = await _context.ProductTasks
                    .Include(t => t.ProductOrder)
                    .FirstOrDefaultAsync(t => t.ProdTask_Id == taskId);

                if (task == null)
                    return Json(new { success = false, message = "Task not found" });

                if (task.Status == "Completed")
                    return Json(new { success = false, message = "Task is already completed" });

                task.Status = "Completed";
                task.CompletedAt = DateTime.UtcNow;
                task.ProgressPercentage = 100;

                _context.ProductTasks.Update(task);

                var incompleteTasks = await _context.ProductTasks
                    .Where(t => t.ProductOrder_Id == task.ProductOrder_Id && t.ProdTask_Id != taskId && t.Status != "Completed")
                    .CountAsync();

                if (incompleteTasks == 0)
                {
                    task.ProductOrder.CompletedAt = DateTime.UtcNow;
                    _context.ProductOrders.Update(task.ProductOrder);
                }

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Task completed successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/CreateQualityIssue")]
        public async Task<IActionResult> CreateQualityIssue([FromBody] CreateQualityIssueRequestDto request)
        {
            if (!IsManufacturerAuthorized())
            {
                return Unauthorized(new { success = false, message = "Unauthorized" });
            }

            try
            {
                if (request?.OrderId <= 0)
                    return Json(new { success = false, message = "Invalid order ID" });

                if (string.IsNullOrWhiteSpace(request.Description))
                    return Json(new { success = false, message = "Description is required" });

                var order = await _context.ProductOrders.FindAsync(request.OrderId);
                if (order == null)
                    return Json(new { success = false, message = "Order not found" });

                var issue = new ProductIssue
                {
                    ProductOrder_Id = order.ProdOrder_Id,
                    Description = request.Description,
                    Status = "Open",
                    ReportedAt = DateTime.UtcNow
                };

                _context.ProductIssues.Add(issue);

                if (request.IsCritical && request.AffectedQuantity > 0)
                {
                    var inventory = await _context.Inventories
                        .Include(i => i.ProductItem)
                        .FirstOrDefaultAsync(i => i.ProductItem.ProdName == order.ProductName);

                    if (inventory != null)
                    {
                        if (inventory.CurrentQuantity >= request.AffectedQuantity)
                        {
                            inventory.CurrentQuantity -= request.AffectedQuantity;
                            inventory.LastUpdatedAt = DateTime.UtcNow;
                            _context.Inventories.Update(inventory);

                            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
                            if (userId > 0)
                            {
                                var transaction = new StockTransaction
                                {
                                    Inventory_Id = inventory.Inventory_Id,
                                    User_Id = userId,
                                    TransactionType = "OUT",
                                    Quantity = request.AffectedQuantity,
                                    Reason = $"Quality Hold: Issue #{issue.ProductIssue_Id} - {request.Description}",
                                    TransactionDate = DateTime.UtcNow
                                };
                                _context.StockTransactions.Add(transaction);
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Quality issue recorded successfully", data = issue });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============== MANUFACTURER DATA APIs ==============

        /// <summary>
        /// Get dashboard metrics for the Manufacturer Dashboard
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetDashboardMetrics")]
        public async Task<IActionResult> GetDashboardMetrics()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var activeOrders = await _context.ProductOrders
                    .Where(po => !po.IsArchived && !po.CompletedAt.HasValue)
                    .CountAsync();

                var todayCompleted = await _context.ProductOrders
                    .Where(po => po.CompletedAt.HasValue && po.CompletedAt.Value.Date == DateTime.UtcNow.Date)
                    .CountAsync();

                var totalTasks = await _context.ProductTasks.CountAsync();
                var completedTasks = await _context.ProductTasks
                    .Where(t => t.Status == "Completed")
                    .CountAsync();
                var inProgressTasks = await _context.ProductTasks
                    .Where(t => t.Status == "In Progress")
                    .CountAsync();

                var pendingOrders = await _context.ProductOrders
                    .Where(po => !po.IsArchived && !po.CompletedAt.HasValue)
                    .CountAsync();

                var lowStockCount = await _context.Inventories
                    .Where(i => i.CurrentQuantity <= i.MinimumQuantity)
                    .CountAsync();

                var openIssues = await _context.ProductIssues
                    .Where(pi => pi.Status == "Open")
                    .CountAsync();

                // Weekly production chart data
                var weekStart = DateTime.UtcNow.Date.AddDays(-(int)DateTime.UtcNow.DayOfWeek + 1);
                var weeklyData = Enumerable.Range(0, 7)
                    .Select(offset => weekStart.AddDays(offset))
                    .Select(date => new
                    {
                        day = date.ToString("ddd"),
                        completed = _context.ProductTasks
                            .Count(t => t.CompletedAt.HasValue && t.CompletedAt.Value.Date == date)
                    })
                    .ToList();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        activeOrders,
                        todayCompleted,
                        pendingOrders,
                        lowStockAlerts = lowStockCount,
                        openIssues,
                        totalTasks,
                        completedTasks,
                        inProgressTasks,
                        weeklyProduction = weeklyData
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get Bill of Materials list
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetBillOfMaterials")]
        public async Task<IActionResult> GetBillOfMaterials()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var boms = await _context.BillOfMaterials
                    .Include(b => b.ProductItem)
                    .Include(b => b.RawMaterial)
                    .Select(b => new
                    {
                        id = b.BOM_Id,
                        productName = b.ProductItem.ProdName,
                        rawMaterialName = b.RawMaterial.ProdName,
                        quantityRequired = b.QuantityRequired,
                        unit = b.Unit,
                        notes = b.Notes,
                        rawMaterialCost = b.RawMaterial.UnitCost,
                        totalCost = b.QuantityRequired * b.RawMaterial.UnitCost,
                        createdAt = b.CreatedAt
                    })
                    .OrderByDescending(b => b.createdAt)
                    .ToListAsync();

                return Json(new { success = true, data = boms });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get raw materials inventory for manufacturer view
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetRawMaterials")]
        public async Task<IActionResult> GetRawMaterials()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var rawMaterials = await _context.Inventories
                    .Include(i => i.ProductItem)
                    .Select(i => new
                    {
                        id = i.Inventory_Id,
                        productId = i.ProductItem_Id,
                        name = i.ProductItem.ProdName,
                        category = i.Category,
                        currentQuantity = i.CurrentQuantity,
                        minimumQuantity = i.MinimumQuantity,
                        unitCost = i.ProductItem.UnitCost,
                        unit = i.ProductItem.Unit,
                        location = i.Location,
                        isLowStock = i.CurrentQuantity <= i.MinimumQuantity,
                        lastUpdated = i.LastUpdatedAt
                    })
                    .OrderBy(rm => rm.name)
                    .ToListAsync();

                return Json(new { success = true, data = rawMaterials });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get quality control data
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetQualityCheckData")]
        public async Task<IActionResult> GetQualityCheckData()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var qualityChecks = await _context.QualityControls
                    .Select(qc => new
                    {
                        id = qc.QC_Id,
                        orderId = qc.ProdOrder_Id,
                        inspectionType = qc.InspectionType,
                        inspectionStatus = qc.InspectionStatus,
                        passedQC = qc.PassedQC,
                        defectPercentage = qc.DefectPercentage,
                        inspectionDate = qc.InspectionDate,
                        inspectedBy = qc.InspectedBy,
                        notes = qc.InspectionNotes
                    })
                    .OrderByDescending(qc => qc.inspectionDate)
                    .ToListAsync();

                var issues = await _context.ProductIssues
                    .Include(pi => pi.ProductOrder)
                    .Select(pi => new
                    {
                        id = pi.ProductIssue_Id,
                        orderNumber = pi.ProductOrder.OrderNumber,
                        productName = pi.ProductOrder.ProductName,
                        description = pi.Description,
                        status = pi.Status,
                        reportedAt = pi.ReportedAt
                    })
                    .OrderByDescending(pi => pi.reportedAt)
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    data = new { qualityChecks, issues }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get production activity logs for manufacturer
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetProductionActivityLogs")]
        public async Task<IActionResult> GetProductionActivityLogs()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var tasks = await _context.ProductTasks
                    .Include(t => t.ProductOrder)
                    .Include(t => t.User)
                    .OrderByDescending(t => t.CreatedAt)
                    .Select(t => new
                    {
                        id = t.ProdTask_Id,
                        taskName = t.TaskName,
                        orderNumber = t.ProductOrder.OrderNumber,
                        productName = t.ProductOrder.ProductName,
                        assignedTo = t.User != null ? $"{t.User.FirstName} {t.User.LastName}" : "Unassigned",
                        status = t.Status,
                        progress = t.ProgressPercentage,
                        startedAt = t.StartedAt,
                        completedAt = t.CompletedAt,
                        createdAt = t.CreatedAt,
                        estimatedMinutes = t.EstimatedDurationMinutes
                    })
                    .ToListAsync();

                return Json(new { success = true, data = tasks });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get manufacturer reports data
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetReportsData")]
        public async Task<IActionResult> GetReportsData()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var totalOrders = await _context.ProductOrders.CountAsync();
                var completedOrders = await _context.ProductOrders
                    .Where(po => po.CompletedAt.HasValue)
                    .CountAsync();
                var totalTasks = await _context.ProductTasks.CountAsync();
                var completedTasks = await _context.ProductTasks
                    .Where(t => t.Status == "Completed")
                    .CountAsync();
                var totalIssues = await _context.ProductIssues.CountAsync();
                var openIssues = await _context.ProductIssues
                    .Where(pi => pi.Status == "Open")
                    .CountAsync();

                var orderCompletionRate = totalOrders > 0
                    ? Math.Round((double)completedOrders / totalOrders * 100, 1) : 0;
                var taskCompletionRate = totalTasks > 0
                    ? Math.Round((double)completedTasks / totalTasks * 100, 1) : 0;

                // Monthly production trend
                var last6Months = Enumerable.Range(0, 6)
                    .Select(i => DateTime.UtcNow.AddMonths(-i))
                    .Reverse()
                    .Select(date => new
                    {
                        month = date.ToString("MMM yyyy"),
                        completed = _context.ProductOrders
                            .Count(po => po.CompletedAt.HasValue &&
                                po.CompletedAt.Value.Month == date.Month &&
                                po.CompletedAt.Value.Year == date.Year),
                        created = _context.ProductOrders
                            .Count(po => po.CreatedAt.Month == date.Month &&
                                po.CreatedAt.Year == date.Year)
                    }).ToList();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        totalOrders,
                        completedOrders,
                        totalTasks,
                        completedTasks,
                        totalIssues,
                        openIssues,
                        orderCompletionRate,
                        taskCompletionRate,
                        monthlyTrend = last6Months
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get product items for manufacturer views (e.g., for BOM product selection)
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetProductItems")]
        public async Task<IActionResult> GetProductItems()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var products = await _context.ProductItems
                    .Select(p => new
                    {
                        id = p.ProductItem_Id,
                        name = p.ProdName,
                        category = p.Category,
                        unit = p.Unit,
                        unitCost = p.UnitCost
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
        /// Get finished products (products that can be manufactured)
        /// These are products that are NOT categorized as "Component" or "Raw Material"
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetFinishedProducts")]
        public async Task<IActionResult> GetFinishedProducts()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                // Get all products that are NOT components or raw materials
                // These are the finished products that can be manufactured
                var finishedProducts = await _context.ProductItems
                    .Where(p => p.Category != "Component" && p.Category != "Raw Material")
                    .Select(p => new
                    {
                        id = p.ProductItem_Id,
                        name = p.ProdName,
                        category = p.Category,
                        unit = p.Unit,
                        unitCost = p.UnitCost
                    })
                    .OrderBy(p => p.name)
                    .ToListAsync();

                return Json(new { success = true, data = finishedProducts });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get raw materials/components that belong to a specific finished product
        /// Returns components that are already defined in the BOM for this product
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetComponentsForProduct")]
        public async Task<IActionResult> GetComponentsForProduct(int productId)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (productId <= 0)
                    return Json(new { success = false, message = "Invalid product ID" });

                // Get all raw materials/components that are already defined in the BOM for this product
                var existingComponents = await _context.BillOfMaterials
                    .Where(b => b.ProductItem_Id == productId)
                    .Select(b => b.RawMaterial_Id)
                    .ToListAsync();

                // Get all component materials from the BOM structure
                var components = await _context.BillOfMaterials
                    .Where(b => b.ProductItem_Id == productId)
                    .Include(b => b.RawMaterial)
                    .Select(b => new
                    {
                        id = b.RawMaterial_Id,
                        name = b.RawMaterial.ProdName,
                        category = b.RawMaterial.Category,
                        unit = b.RawMaterial.Unit,
                        unitCost = b.RawMaterial.UnitCost
                    })
                    .Distinct()
                    .OrderBy(c => c.name)
                    .ToListAsync();

                return Json(new { success = true, data = components });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get all available raw materials that can be used as components
        /// This returns only items with Category = "Component" or "Raw Material"
        /// Optionally filter by product to show only components for that product's BOM
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetAvailableRawMaterials")]
        public async Task<IActionResult> GetAvailableRawMaterials(int? excludeProductId = null, int? forProductId = null)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                // If forProductId is specified, get only components for that product
                if (forProductId.HasValue && forProductId.Value > 0)
                {
                    // Get raw materials/components that are already defined in the BOM for this product
                    var productComponents = await _context.BillOfMaterials
                        .Where(b => b.ProductItem_Id == forProductId.Value && b.IsActive)
                        .Include(b => b.RawMaterial)
                        .Select(b => new
                        {
                            id = b.RawMaterial_Id,
                            name = b.RawMaterial.ProdName,
                            category = b.RawMaterial.Category,
                            unit = b.RawMaterial.Unit,
                            unitCost = b.RawMaterial.UnitCost
                        })
                        .Distinct()
                        .OrderBy(c => c.name)
                        .ToListAsync();

                    return Json(new { success = true, data = productComponents });
                }

                var query = _context.ProductItems.AsQueryable();

                // If excludeProductId is provided, exclude it from the results
                // This prevents a product from being its own component
                if (excludeProductId.HasValue && excludeProductId.Value > 0)
                {
                    query = query.Where(p => p.ProductItem_Id != excludeProductId.Value);
                }

                var rawMaterials = await query
                    .Select(p => new
                    {
                        id = p.ProductItem_Id,
                        name = p.ProdName,
                        category = p.Category,
                        unit = p.Unit,
                        unitCost = p.UnitCost
                    })
                    .OrderBy(p => p.name)
                    .ToListAsync();

                return Json(new { success = true, data = rawMaterials });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============== PRIORITY FUNCTIONS (1-3) ==============

        /// <summary>
        /// FUNCTION 1: Get detailed production order information
        /// View orders with all related data (tasks, statuses, materials consumed)
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetProductionOrderDetails")]
        public async Task<IActionResult> GetProductionOrderDetails(int orderId)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (orderId <= 0)
                    return Json(new { success = false, message = "Invalid order ID" });

                var order = await _context.ProductOrders
                    .Include(po => po.ProductTasks)
                    .Include(po => po.ProductionStatuses)
                    .Include(po => po.MaterialConsumptions)
                        .ThenInclude(mc => mc.Inventory)
                            .ThenInclude(i => i.ProductItem)
                    .Include(po => po.ProductIssues)
                    .FirstOrDefaultAsync(po => po.ProdOrder_Id == orderId);

                if (order == null)
                    return Json(new { success = false, message = "Order not found" });

                var orderDetails = new
                {
                    orderId = order.ProdOrder_Id,
                    orderNumber = order.OrderNumber,
                    productName = order.ProductName,
                    quantity = order.Quantity,
                    sales = order.Sales,
                    dueDate = order.DueDate,
                    createdAt = order.CreatedAt,
                    completedAt = order.CompletedAt,
                    currentStatus = order.CurrentStatus,
                    overallProgress = order.OverallProgress,
                    estimatedCompletionDate = order.EstimatedCompletionDate,
                    notes = order.Notes,
                    isArchived = order.IsArchived,

                    tasks = order.ProductTasks.Select(t => new
                    {
                        taskId = t.ProdTask_Id,
                        taskName = t.TaskName,
                        status = t.Status,
                        progress = t.ProgressPercentage,
                        estimatedMinutes = t.EstimatedDurationMinutes,
                        startedAt = t.StartedAt,
                        completedAt = t.CompletedAt
                    }).ToList(),

                    productionStatuses = order.ProductionStatuses
                        .OrderByDescending(ps => ps.TransitionDate)
                        .Select(ps => new
                        {
                            statusId = ps.ProductionStatus_Id,
                            status = ps.Status,
                            progressPercentage = ps.ProgressPercentage,
                            transitionDate = ps.TransitionDate,
                            expectedCompletionDate = ps.ExpectedCompletionDate,
                            actualCompletionDate = ps.ActualCompletionDate,
                            notes = ps.Notes
                        }).ToList(),

                    materialsConsumed = order.MaterialConsumptions.Select(mc => new
                    {
                        consumptionId = mc.MaterialConsumption_Id,
                        materialName = mc.Inventory?.ProductItem?.ProdName,
                        quantityConsumed = mc.QuantityConsumed,
                        consumptionDate = mc.ConsumptionDate,
                        notes = mc.Notes
                    }).ToList(),

                    issues = order.ProductIssues.Select(pi => new
                    {
                        issueId = pi.ProductIssue_Id,
                        description = pi.Description,
                        status = pi.Status,
                        reportedAt = pi.ReportedAt
                    }).ToList()
                };

                return Json(new { success = true, data = orderDetails });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error retrieving order details: {ex.Message}" });
            }
        }

        /// <summary>
        /// FUNCTION 2A: Get Bill of Materials for a specific product
        /// Shows what raw materials are needed to manufacture a product
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetBOMByProduct")]
        public async Task<IActionResult> GetBOMByProduct(int productItemId, bool activeOnly = true)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (productItemId <= 0)
                    return Json(new { success = false, message = "Invalid product ID" });

                var product = await _context.ProductItems.FindAsync(productItemId);
                if (product == null)
                    return Json(new { success = false, message = "Product not found" });

                var query = _context.BillOfMaterials
                    .Include(b => b.ProductItem)
                    .Include(b => b.RawMaterial)
                    .Where(b => b.ProductItem_Id == productItemId);

                if (activeOnly)
                {
                    query = query.Where(b => b.IsActive && b.Status == "Active");
                }

                var bomItems = await query
                    .Select(b => new
                    {
                        bomId = b.BOM_Id,
                        productName = b.ProductItem.ProdName,
                        rawMaterialId = b.RawMaterial_Id,
                        rawMaterialName = b.RawMaterial.ProdName,
                        rawMaterialCategory = b.RawMaterial.Category,
                        quantityRequired = b.QuantityRequired,
                        unit = b.Unit,
                        unitCost = b.RawMaterial.UnitCost,
                        totalCost = b.QuantityRequired * b.RawMaterial.UnitCost,
                        notes = b.Notes,
                        version = b.Version,
                        status = b.Status,
                        isActive = b.IsActive,
                        effectiveDate = b.EffectiveDate,
                        createdAt = b.CreatedAt,
                        updatedAt = b.UpdatedAt
                    })
                    .OrderBy(b => b.rawMaterialName)
                    .ToListAsync();

                var totalBOMCost = bomItems.Sum(b => b.totalCost);

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        productId = productItemId,
                        productName = product.ProdName,
                        bomItems,
                        totalBOMCost,
                        itemCount = bomItems.Count,
                        activeOnly
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error retrieving BOM: {ex.Message}" });
            }
        }

        /// <summary>
        /// FUNCTION 2B: Create new Bill of Material entry
        /// Defines what raw materials are needed for a product
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/CreateBOM")]
        public async Task<IActionResult> CreateBOM([FromBody] CreateBOMRequestDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null)
                    return Json(new { success = false, message = "Invalid request data" });

                if (request.ProductItem_Id <= 0 || request.RawMaterial_Id <= 0)
                    return Json(new { success = false, message = "Invalid product or raw material ID" });

                if (request.QuantityRequired <= 0)
                    return Json(new { success = false, message = "Quantity required must be greater than 0" });

                if (string.IsNullOrWhiteSpace(request.Unit))
                    return Json(new { success = false, message = "Unit is required" });

                _logger.LogInformation("CreateBOM: ProductId={ProductId}, MaterialId={MaterialId}, Qty={Qty}, Version={Version}",
                    request.ProductItem_Id, request.RawMaterial_Id, request.QuantityRequired, request.Version);

                // Check if product exists
                var product = await _context.ProductItems.FindAsync(request.ProductItem_Id);
                if (product == null)
                    return Json(new { success = false, message = "Product not found" });

                // Check if raw material exists
                var rawMaterial = await _context.ProductItems.FindAsync(request.RawMaterial_Id);
                if (rawMaterial == null)
                    return Json(new { success = false, message = "Raw material not found" });

                // Prevent a product from being its own component
                if (request.ProductItem_Id == request.RawMaterial_Id)
                    return Json(new { success = false, message = "A product cannot be its own raw material" });

                // Check for duplicate BOM entry (same product + material + version)
                var version = request.Version ?? "1.0";
                var duplicate = await _context.BillOfMaterials
                    .AnyAsync(b => b.ProductItem_Id == request.ProductItem_Id
                                && b.RawMaterial_Id == request.RawMaterial_Id
                                && b.Version == version);
                if (duplicate)
                {
                    _logger.LogWarning("CreateBOM: Duplicate entry for Product={Product}, Material={Material}, Version={Version}",
                        product.ProdName, rawMaterial.ProdName, version);
                    return Json(new { success = false, message = $"A BOM entry already exists for {product.ProdName} with material {rawMaterial.ProdName} at version {version}" });
                }

                // Get current user
                var currentUser = HttpContext.Session.GetString("UserName") ?? "System";
                var status = request.Status ?? "Draft";
                var isActive = status == "Active";

                var bom = new BillOfMaterial
                {
                    ProductItem_Id = request.ProductItem_Id,
                    RawMaterial_Id = request.RawMaterial_Id,
                    QuantityRequired = request.QuantityRequired,
                    Unit = request.Unit ?? "pcs",
                    Notes = request.Notes ?? "",
                    Version = version,
                    Status = status,
                    EffectiveDate = request.EffectiveDate ?? (isActive ? DateTime.UtcNow : null),
                    IsActive = isActive,
                    ApprovedBy = isActive ? currentUser : null,
                    ApprovedAt = isActive ? DateTime.UtcNow : null,
                    CreatedBy = currentUser,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _context.BillOfMaterials.AddAsync(bom);
                await _context.SaveChangesAsync();

                _logger.LogInformation("CreateBOM: Successfully created BOM Id={BomId} for Product={Product} with Material={Material}",
                    bom.BOM_Id, product.ProdName, rawMaterial.ProdName);

                return Json(new
                {
                    success = true,
                    message = "Bill of Material created successfully",
                    data = new
                    {
                        bomId = bom.BOM_Id,
                        productName = product.ProdName,
                        rawMaterialName = rawMaterial.ProdName,
                        quantityRequired = bom.QuantityRequired,
                        unit = bom.Unit,
                        version = bom.Version,
                        status = bom.Status,
                        effectiveDate = bom.EffectiveDate
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateBOM: Failed to create BOM for ProductId={ProductId}", request?.ProductItem_Id);
                return Json(new { success = false, message = $"Error creating BOM: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get all BOMs with details
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetAllBOMs")]
        public async Task<IActionResult> GetAllBOMs()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var boms = await _context.BillOfMaterials
                    .Include(b => b.ProductItem)
                    .Include(b => b.RawMaterial)
                    .Where(b => b.Status != "Obsolete")
                    .Select(b => new
                    {
                        bomId = b.BOM_Id,
                        productItemId = b.ProductItem_Id,
                        productName = b.ProductItem.ProdName,
                        category = b.ProductItem.Category,
                        rawMaterialId = b.RawMaterial_Id,
                        rawMaterialName = b.RawMaterial.ProdName,
                        rawMaterialCategory = b.RawMaterial.Category,
                        quantityRequired = b.QuantityRequired,
                        unit = b.Unit,
                        unitCost = b.RawMaterial.UnitCost,
                        totalCost = b.QuantityRequired * b.RawMaterial.UnitCost,
                        version = b.Version,
                        status = b.Status,
                        isActive = b.IsActive,
                        effectiveDate = b.EffectiveDate,
                        expiryDate = b.ExpiryDate,
                        notes = b.Notes,
                        createdBy = b.CreatedBy,
                        approvedBy = b.ApprovedBy,
                        approvedAt = b.ApprovedAt,
                        createdAt = b.CreatedAt,
                        updatedAt = b.UpdatedAt
                    })
                    .OrderByDescending(b => b.createdAt)
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    data = boms
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllBOMs: Failed to retrieve BOMs");
                return Json(new { success = false, message = $"Error retrieving BOMs: {ex.Message}" });
            }
        }

        /// <summary>
        /// Update an existing Bill of Material entry
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/UpdateBOM")]
        public async Task<IActionResult> UpdateBOM([FromBody] UpdateBOMRequestDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null || request.BOM_Id <= 0)
                    return Json(new { success = false, message = "Invalid request data" });

                var bom = await _context.BillOfMaterials
                    .Include(b => b.ProductItem)
                    .Include(b => b.RawMaterial)
                    .FirstOrDefaultAsync(b => b.BOM_Id == request.BOM_Id);

                if (bom == null)
                    return Json(new { success = false, message = "BOM not found" });

                // Update raw material if provided
                if (request.RawMaterial_Id.HasValue && request.RawMaterial_Id.Value > 0)
                {
                    var rawMaterialExists = await _context.ProductItems.AnyAsync(p => p.ProductItem_Id == request.RawMaterial_Id.Value);
                    if (!rawMaterialExists)
                        return Json(new { success = false, message = "Raw material not found" });
                    bom.RawMaterial_Id = request.RawMaterial_Id.Value;
                }

                // Update fields if provided
                if (request.QuantityRequired.HasValue && request.QuantityRequired.Value > 0)
                    bom.QuantityRequired = request.QuantityRequired.Value;

                if (!string.IsNullOrWhiteSpace(request.Unit))
                    bom.Unit = request.Unit;

                if (!string.IsNullOrWhiteSpace(request.Version))
                    bom.Version = request.Version;

                if (!string.IsNullOrWhiteSpace(request.Status))
                {
                    bom.Status = request.Status;
                    // Keep IsActive in sync with Status
                    if (request.Status == "Active")
                    {
                        bom.IsActive = true;
                        bom.EffectiveDate ??= DateTime.UtcNow;
                    }
                    else if (request.Status == "Inactive" || request.Status == "Obsolete")
                    {
                        bom.IsActive = false;
                    }
                }

                if (request.EffectiveDate.HasValue)
                    bom.EffectiveDate = request.EffectiveDate;

                if (request.ExpiryDate.HasValue)
                    bom.ExpiryDate = request.ExpiryDate;

                // Allow clearing notes by sending empty string
                if (request.Notes != null)
                    bom.Notes = request.Notes;

                bom.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Reload RawMaterial navigation property in case it was changed
                await _context.Entry(bom).Reference(b => b.RawMaterial).LoadAsync();

                return Json(new
                {
                    success = true,
                    message = "BOM updated successfully",
                    data = new
                    {
                        bomId = bom.BOM_Id,
                        productName = bom.ProductItem.ProdName,
                        rawMaterialName = bom.RawMaterial.ProdName,
                        quantityRequired = bom.QuantityRequired,
                        unit = bom.Unit,
                        version = bom.Version,
                        status = bom.Status,
                        effectiveDate = bom.EffectiveDate,
                        expiryDate = bom.ExpiryDate,
                        updatedAt = bom.UpdatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error updating BOM: {ex.Message}" });
            }
        }

        /// <summary>
        /// Archive a BOM entry (marks it as Obsolete and stores the reason)
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/ArchiveBOM")]
        public async Task<IActionResult> ArchiveBOM([FromBody] ArchiveBOMRequestDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null || request.BOM_Id <= 0)
                    return Json(new { success = false, message = "Invalid request data" });

                var bom = await _context.BillOfMaterials
                    .Include(b => b.ProductItem)
                    .Include(b => b.RawMaterial)
                    .FirstOrDefaultAsync(b => b.BOM_Id == request.BOM_Id);

                if (bom == null)
                    return Json(new { success = false, message = "BOM not found" });

                var userName = HttpContext.Session.GetString("UserName") ?? "Unknown";

                bom.IsActive = false;
                bom.Status = "Obsolete";
                bom.ExpiryDate = DateTime.UtcNow;
                bom.Notes = string.IsNullOrWhiteSpace(bom.Notes)
                    ? $"Archived by {userName}"
                    : $"{bom.Notes}\nArchived by {userName}";
                bom.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = $"BOM for {bom.ProductItem.ProdName} has been archived successfully"
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error archiving BOM: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get all archived (Obsolete) BOM entries
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetArchivedBOMs")]
        public async Task<IActionResult> GetArchivedBOMs()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var boms = await _context.BillOfMaterials
                    .Include(b => b.ProductItem)
                    .Include(b => b.RawMaterial)
                    .Where(b => b.Status == "Obsolete")
                    .Select(b => new
                    {
                        bomId = b.BOM_Id,
                        productItemId = b.ProductItem_Id,
                        productName = b.ProductItem.ProdName,
                        category = b.ProductItem.Category,
                        rawMaterialId = b.RawMaterial_Id,
                        rawMaterialName = b.RawMaterial.ProdName,
                        rawMaterialCategory = b.RawMaterial.Category,
                        quantityRequired = b.QuantityRequired,
                        unit = b.Unit,
                        version = b.Version,
                        status = b.Status,
                        effectiveDate = b.EffectiveDate,
                        archivedDate = b.ExpiryDate,
                        notes = b.Notes,
                        createdBy = b.CreatedBy,
                        createdAt = b.CreatedAt
                    })
                    .OrderByDescending(b => b.archivedDate)
                    .ToListAsync();

                return Json(new { success = true, data = boms });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error retrieving archived BOMs: {ex.Message}" });
            }
        }

        /// <summary>
        /// Activate a BOM version (make it the active version for production)
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/ActivateBOM")]
        public async Task<IActionResult> ActivateBOM([FromBody] ActivateBOMRequestDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null || request.BOM_Id <= 0)
                    return Json(new { success = false, message = "Invalid request data" });

                var bom = await _context.BillOfMaterials
                    .Include(b => b.ProductItem)
                    .Include(b => b.RawMaterial)
                    .FirstOrDefaultAsync(b => b.BOM_Id == request.BOM_Id);

                if (bom == null)
                    return Json(new { success = false, message = "BOM not found" });

                // Deactivate other active BOMs for the same product and raw material
                var otherBoms = await _context.BillOfMaterials
                    .Where(b => b.ProductItem_Id == bom.ProductItem_Id &&
                               b.RawMaterial_Id == bom.RawMaterial_Id &&
                               b.BOM_Id != request.BOM_Id &&
                               b.IsActive)
                    .ToListAsync();

                foreach (var other in otherBoms)
                {
                    other.IsActive = false;
                    other.Status = "Inactive";
                    other.ExpiryDate = DateTime.UtcNow;
                    other.UpdatedAt = DateTime.UtcNow;
                }

                // Activate the requested BOM
                bom.IsActive = true;
                bom.Status = "Active";
                bom.EffectiveDate = DateTime.UtcNow;
                bom.ApprovedBy = request.ApprovedBy ?? HttpContext.Session.GetString("UserName");
                bom.ApprovedAt = DateTime.UtcNow;
                bom.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = $"BOM version {bom.Version} activated successfully",
                    data = new
                    {
                        bomId = bom.BOM_Id,
                        productName = bom.ProductItem.ProdName,
                        rawMaterialName = bom.RawMaterial.ProdName,
                        version = bom.Version,
                        status = bom.Status,
                        effectiveDate = bom.EffectiveDate,
                        approvedBy = bom.ApprovedBy,
                        approvedAt = bom.ApprovedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error activating BOM: {ex.Message}" });
            }
        }

        /// <summary>
        /// Deactivate a BOM version
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/DeactivateBOM")]
        public async Task<IActionResult> DeactivateBOM([FromBody] DeactivateBOMRequestDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null || request.BOM_Id <= 0)
                    return Json(new { success = false, message = "Invalid request data" });

                var bom = await _context.BillOfMaterials
                    .Include(b => b.ProductItem)
                    .Include(b => b.RawMaterial)
                    .FirstOrDefaultAsync(b => b.BOM_Id == request.BOM_Id);

                if (bom == null)
                    return Json(new { success = false, message = "BOM not found" });

                bom.IsActive = false;
                bom.Status = "Inactive";
                bom.ExpiryDate = DateTime.UtcNow;
                bom.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = $"BOM version {bom.Version} deactivated successfully",
                    data = new
                    {
                        bomId = bom.BOM_Id,
                        productName = bom.ProductItem.ProdName,
                        rawMaterialName = bom.RawMaterial.ProdName,
                        version = bom.Version,
                        status = bom.Status,
                        expiryDate = bom.ExpiryDate
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error deactivating BOM: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get all BOM versions for a product
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetBOMVersions")]
        public async Task<IActionResult> GetBOMVersions(int productItemId)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (productItemId <= 0)
                    return Json(new { success = false, message = "Invalid product ID" });

                var product = await _context.ProductItems.FindAsync(productItemId);
                if (product == null)
                    return Json(new { success = false, message = "Product not found" });

                var versions = await _context.BillOfMaterials
                    .Where(b => b.ProductItem_Id == productItemId)
                    .Include(b => b.RawMaterial)
                    .Select(b => new
                    {
                        bomId = b.BOM_Id,
                        version = b.Version,
                        status = b.Status,
                        isActive = b.IsActive,
                        rawMaterialName = b.RawMaterial.ProdName,
                        quantityRequired = b.QuantityRequired,
                        unit = b.Unit,
                        effectiveDate = b.EffectiveDate,
                        expiryDate = b.ExpiryDate,
                        createdBy = b.CreatedBy,
                        approvedBy = b.ApprovedBy,
                        approvedAt = b.ApprovedAt,
                        createdAt = b.CreatedAt
                    })
                    .OrderByDescending(b => b.version)
                    .ThenByDescending(b => b.createdAt)
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        productId = productItemId,
                        productName = product.ProdName,
                        versions
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error retrieving BOM versions: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get detailed BOM information with material requirements
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetBOMDetails")]
        public async Task<IActionResult> GetBOMDetails(int bomId)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (bomId <= 0)
                    return Json(new { success = false, message = "Invalid BOM ID" });

                var bom = await _context.BillOfMaterials
                    .Include(b => b.ProductItem)
                    .Include(b => b.RawMaterial)
                    .FirstOrDefaultAsync(b => b.BOM_Id == bomId);

                if (bom == null)
                    return Json(new { success = false, message = "BOM not found" });

                // Check inventory availability
                var inventory = await _context.Inventories
                    .FirstOrDefaultAsync(i => i.ProductItem_Id == bom.RawMaterial_Id);

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        bomId = bom.BOM_Id,
                        productId = bom.ProductItem_Id,
                        productName = bom.ProductItem.ProdName,
                        rawMaterialId = bom.RawMaterial_Id,
                        rawMaterialName = bom.RawMaterial.ProdName,
                        quantityRequired = bom.QuantityRequired,
                        unit = bom.Unit,
                        unitCost = bom.RawMaterial.UnitCost,
                        totalCost = bom.QuantityRequired * bom.RawMaterial.UnitCost,
                        version = bom.Version,
                        status = bom.Status,
                        isActive = bom.IsActive,
                        effectiveDate = bom.EffectiveDate,
                        expiryDate = bom.ExpiryDate,
                        notes = bom.Notes,
                        createdBy = bom.CreatedBy,
                        approvedBy = bom.ApprovedBy,
                        approvedAt = bom.ApprovedAt,
                        createdAt = bom.CreatedAt,
                        updatedAt = bom.UpdatedAt,
                        inventory = inventory != null ? new
                        {
                            available = inventory.CurrentQuantity,
                            minimum = inventory.MinimumQuantity,
                            isLowStock = inventory.CurrentQuantity <= inventory.MinimumQuantity
                        } : null
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error retrieving BOM details: {ex.Message}" });
            }
        }

        /// <summary>
        /// Calculate material requirements for a production order
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/CalculateMaterialRequirements")]
        public async Task<IActionResult> CalculateMaterialRequirements(int productItemId, int quantity)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (productItemId <= 0)
                    return Json(new { success = false, message = "Invalid product ID" });

                if (quantity <= 0)
                    return Json(new { success = false, message = "Quantity must be greater than 0" });

                var product = await _context.ProductItems.FindAsync(productItemId);
                if (product == null)
                    return Json(new { success = false, message = "Product not found" });

                // Get active BOM for this product
                var activeBOM = await _context.BillOfMaterials
                    .Where(b => b.ProductItem_Id == productItemId && b.IsActive && b.Status == "Active")
                    .Include(b => b.RawMaterial)
                    .ToListAsync();

                if (!activeBOM.Any())
                    return Json(new
                    {
                        success = false,
                        message = "No active BOM found for this product. Please activate a BOM version first."
                    });

                var requirements = new List<object>();
                var totalCost = 0m;
                var allAvailable = true;

                foreach (var bomItem in activeBOM)
                {
                    var required = bomItem.QuantityRequired * quantity;

                    // Check inventory
                    var inventory = await _context.Inventories
                        .FirstOrDefaultAsync(i => i.ProductItem_Id == bomItem.RawMaterial_Id);

                    var available = inventory?.CurrentQuantity ?? 0;
                    var shortage = Math.Max(0, required - available);
                    var isSufficient = available >= required;

                    if (!isSufficient)
                        allAvailable = false;

                    var itemCost = bomItem.QuantityRequired * bomItem.RawMaterial.UnitCost * quantity;
                    totalCost += itemCost;

                    requirements.Add(new
                    {
                        rawMaterialId = bomItem.RawMaterial_Id,
                        rawMaterialName = bomItem.RawMaterial.ProdName,
                        requiredPerUnit = bomItem.QuantityRequired,
                        totalRequired = required,
                        available,
                        shortage,
                        unit = bomItem.Unit,
                        unitCost = bomItem.RawMaterial.UnitCost,
                        totalCost = itemCost,
                        isSufficient,
                        bomVersion = bomItem.Version
                    });
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        productId = productItemId,
                        productName = product.ProdName,
                        quantityToProduce = quantity,
                        requirements,
                        totalCost,
                        allMaterialsAvailable = allAvailable,
                        canStartProduction = allAvailable
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error calculating requirements: {ex.Message}" });
            }
        }

        /// <summary>
        /// FUNCTION 3: Check material availability for production
        /// Verifies if sufficient raw materials exist in inventory before starting production
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/CheckMaterialAvailability")]
        public async Task<IActionResult> CheckMaterialAvailability(int? productItemId = null, int? quantity = null, int? materialId = null, decimal? requiredQuantity = null)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                // Handle single material availability check (used in BOM creation modal)
                if (materialId.HasValue && requiredQuantity.HasValue)
                {
                    if (materialId.Value <= 0)
                        return Json(new { success = false, message = "Invalid material ID" });

                    if (requiredQuantity.Value <= 0)
                        return Json(new { success = false, message = "Quantity must be greater than 0" });

                    var material = await _context.ProductItems.FindAsync(materialId.Value);
                    if (material == null)
                        return Json(new { success = false, message = "Material not found" });

                    var inventory = await _context.Inventories
                        .FirstOrDefaultAsync(i => i.ProductItem_Id == materialId.Value);

                    var available = inventory?.CurrentQuantity ?? 0;
                    var isAvailable = available >= requiredQuantity.Value;
                    var isLowStock = inventory != null && available <= inventory.MinimumQuantity;

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            materialId = materialId.Value,
                            materialName = material.ProdName,
                            requiredQuantity = requiredQuantity.Value,
                            availableQuantity = available,
                            isAvailable,
                            isLowStock,
                            unit = material.Unit,
                            shortage = isAvailable ? 0 : (requiredQuantity.Value - available)
                        }
                    });
                }

                // Handle full product BOM availability check (original functionality)
                if (!productItemId.HasValue || !quantity.HasValue)
                    return Json(new { success = false, message = "Please provide either (materialId + requiredQuantity) or (productItemId + quantity)" });

                if (productItemId.Value <= 0)
                    return Json(new { success = false, message = "Invalid product ID" });

                if (quantity.Value <= 0)
                    return Json(new { success = false, message = "Quantity must be greater than 0" });

                var product = await _context.ProductItems.FindAsync(productItemId.Value);
                if (product == null)
                    return Json(new { success = false, message = "Product not found" });

                // Get active BOM for this product
                var bom = await _context.BillOfMaterials
                    .Include(b => b.RawMaterial)
                    .Where(b => b.ProductItem_Id == productItemId.Value && b.IsActive && b.Status == "Active")
                    .ToListAsync();

                if (!bom.Any())
                    return Json(new
                    {
                        success = false,
                        message = "No active Bill of Materials found for this product. Please activate a BOM version first.",
                        canProduce = false
                    });

                var availability = new List<object>();
                var allMaterialsAvailable = true;
                var totalShortage = 0m;

                foreach (var item in bom)
                {
                    // Find inventory for this raw material
                    var inventory = await _context.Inventories
                        .Include(i => i.ProductItem)
                        .FirstOrDefaultAsync(i => i.ProductItem_Id == item.RawMaterial_Id);

                    var required = item.QuantityRequired * quantity.Value;
                    var available = inventory?.CurrentQuantity ?? 0;
                    var sufficient = available >= required;
                    var shortage = sufficient ? 0 : (required - available);

                    if (!sufficient)
                    {
                        allMaterialsAvailable = false;
                        totalShortage += shortage;
                    }

                    availability.Add(new
                    {
                        rawMaterialId = item.RawMaterial_Id,
                        rawMaterialName = item.RawMaterial?.ProdName,
                        category = item.RawMaterial?.Category,
                        requiredPerUnit = item.QuantityRequired,
                        totalRequired = required,
                        available,
                        sufficient,
                        shortage,
                        unit = item.Unit,
                        bomVersion = item.Version,
                        inventoryStatus = inventory == null ? "Not in inventory" :
                                        (available <= 0 ? "Out of stock" :
                                        (available <= inventory.MinimumQuantity ? "Low stock" : "In stock"))
                    });
                }

                return Json(new
                {
                    success = true,
                    canProduce = allMaterialsAvailable,
                    data = new
                    {
                        productId = productItemId.Value,
                        productName = product.ProdName,
                        requestedQuantity = quantity.Value,
                        allMaterialsAvailable,
                        materialCount = bom.Count,
                        materialsAvailable = bom.Count - availability.Count(a => !(bool)((dynamic)a).sufficient),
                        materialsList = availability,
                        recommendation = allMaterialsAvailable
                            ? "All materials are available. Production can proceed."
                            : $"Material shortage detected. Cannot produce {quantity.Value} units. Please restock {totalShortage} units of materials."
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error checking material availability: {ex.Message}" });
            }
        }

        /// <summary>
        /// FUNCTION 4: Update Production Status
        /// Moves production order through workflow stages and tracks progress
        /// Stages: Design ? RawMaterial ? Assembly ? Testing ? Packaging ? Ready ? Completed
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/UpdateProductionStatus")]
        public async Task<IActionResult> UpdateProductionStatus([FromBody] UpdateProductionStatusRequestDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null)
                    return Json(new { success = false, message = "Invalid request data" });

                if (request.ProductOrder_Id <= 0)
                    return Json(new { success = false, message = "Invalid order ID" });

                if (string.IsNullOrWhiteSpace(request.Status))
                    return Json(new { success = false, message = "Status is required" });

                if (request.ProgressPercentage < 0 || request.ProgressPercentage > 100)
                    return Json(new { success = false, message = "Progress percentage must be between 0 and 100" });

                // Validate status is one of the allowed workflow stages
                var validStatuses = new[] { "Design", "RawMaterial", "Assembly", "Testing", "Packaging", "Ready", "Completed" };
                if (!validStatuses.Contains(request.Status))
                    return Json(new { success = false, message = $"Invalid status. Must be one of: {string.Join(", ", validStatuses)}" });

                var productOrder = await _context.ProductOrders.FindAsync(request.ProductOrder_Id);
                if (productOrder == null)
                    return Json(new { success = false, message = "Product order not found" });

                // Store previous status for tracking
                var previousStatus = productOrder.CurrentStatus;

                // Create new status entry for history
                var productionStatus = new ProductionStatus
                {
                    ProductOrder_Id = request.ProductOrder_Id,
                    Status = request.Status,
                    ProgressPercentage = request.ProgressPercentage,
                    Notes = request.Notes,
                    ExpectedCompletionDate = request.ExpectedCompletionDate,
                    TransitionDate = DateTime.UtcNow
                };

                await _context.ProductionStatuses.AddAsync(productionStatus);

                // Update the ProductOrder with current status
                productOrder.CurrentStatus = request.Status;
                productOrder.OverallProgress = request.ProgressPercentage;
                productOrder.EstimatedCompletionDate = request.ExpectedCompletionDate;

                // If status is "Completed", mark the order as complete
                if (request.Status == "Completed")
                {
                    productOrder.CompletedAt = DateTime.UtcNow;
                    productionStatus.ActualCompletionDate = DateTime.UtcNow;

                    // Add completed product to inventory
                    var productItem = await _context.ProductItems
                        .FirstOrDefaultAsync(p => p.ProdName == productOrder.ProductName);

                    if (productItem != null)
                    {
                        var inventory = await _context.Inventories
                            .FirstOrDefaultAsync(i => i.ProductItem_Id == productItem.ProductItem_Id);

                        if (inventory != null)
                        {
                            // Add manufactured quantity to inventory
                            inventory.CurrentQuantity += productOrder.Quantity;
                            inventory.LastUpdatedAt = DateTime.UtcNow;
                            _context.Inventories.Update(inventory);

                            // Create stock transaction for completed production
                            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
                            if (userId > 0)
                            {
                                var transaction = new StockTransaction
                                {
                                    Inventory_Id = inventory.Inventory_Id,
                                    User_Id = userId,
                                    TransactionType = "IN",
                                    Quantity = productOrder.Quantity,
                                    Reason = $"Production Completed: Order {productOrder.OrderNumber} - Manufactured {productOrder.Quantity} units",
                                    TransactionDate = DateTime.UtcNow
                                };
                                await _context.StockTransactions.AddAsync(transaction);
                            }
                        }
                    }
                }

                _context.ProductOrders.Update(productOrder);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = $"Production status updated successfully from '{previousStatus}' to '{request.Status}'",
                    data = new
                    {
                        orderId = productOrder.ProdOrder_Id,
                        orderNumber = productOrder.OrderNumber,
                        previousStatus,
                        currentStatus = productOrder.CurrentStatus,
                        overallProgress = productOrder.OverallProgress,
                        transitionDate = productionStatus.TransitionDate,
                        isCompleted = productOrder.CompletedAt.HasValue,
                        completedAt = productOrder.CompletedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error updating production status: {ex.Message}" });
            }
        }

        /// <summary>
        /// FUNCTION 5: Consume Raw Material
        /// Deducts raw materials from inventory during production
        /// Automatically creates stock transaction records and checks for low stock
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/ConsumeMaterial")]
        public async Task<IActionResult> ConsumeMaterial([FromBody] ConsumeRawMaterialRequestDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null)
                    return Json(new { success = false, message = "Invalid request data" });

                if (request.ProductOrder_Id <= 0)
                    return Json(new { success = false, message = "Invalid order ID" });

                if (request.Inventory_Id <= 0)
                    return Json(new { success = false, message = "Invalid inventory ID" });

                if (request.QuantityConsumed <= 0)
                    return Json(new { success = false, message = "Quantity consumed must be greater than 0" });

                var productOrder = await _context.ProductOrders.FindAsync(request.ProductOrder_Id);
                if (productOrder == null)
                    return Json(new { success = false, message = "Product order not found" });

                var inventory = await _context.Inventories
                    .Include(i => i.ProductItem)
                    .FirstOrDefaultAsync(i => i.Inventory_Id == request.Inventory_Id);

                if (inventory == null)
                    return Json(new { success = false, message = "Inventory item not found" });

                // Check if sufficient quantity is available
                if (inventory.CurrentQuantity < request.QuantityConsumed)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Insufficient inventory. Available: {inventory.CurrentQuantity} {inventory.ProductItem?.Unit}, Required: {request.QuantityConsumed} {inventory.ProductItem?.Unit}",
                        data = new
                        {
                            materialName = inventory.ProductItem?.ProdName,
                            available = inventory.CurrentQuantity,
                            requested = request.QuantityConsumed,
                            shortage = request.QuantityConsumed - inventory.CurrentQuantity
                        }
                    });
                }

                // Create consumption record
                var consumption = new MaterialConsumption
                {
                    ProductOrder_Id = request.ProductOrder_Id,
                    Inventory_Id = request.Inventory_Id,
                    QuantityConsumed = request.QuantityConsumed,
                    ConsumptionDate = DateTime.UtcNow,
                    Notes = request.Notes,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.MaterialConsumptions.AddAsync(consumption);

                // Store pre-consumption values for response
                var previousQuantity = inventory.CurrentQuantity;

                // Deduct from inventory
                inventory.CurrentQuantity -= (int)request.QuantityConsumed;
                inventory.LastUpdatedAt = DateTime.UtcNow;

                var willBeLowStock = inventory.CurrentQuantity <= inventory.MinimumQuantity;
                var isNowOutOfStock = inventory.CurrentQuantity <= 0;

                _context.Inventories.Update(inventory);

                // Create stock transaction record
                var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
                if (userId > 0)
                {
                    var transaction = new StockTransaction
                    {
                        Inventory_Id = request.Inventory_Id,
                        User_Id = userId,
                        TransactionType = "Consumption",
                        Quantity = (int)request.QuantityConsumed,
                        Reason = $"Material Consumed - Order {productOrder.OrderNumber}: {request.Notes}",
                        TransactionDate = DateTime.UtcNow
                    };

                    await _context.StockTransactions.AddAsync(transaction);
                }

                await _context.SaveChangesAsync();

                // Prepare warning messages
                var warnings = new List<string>();
                if (isNowOutOfStock)
                {
                    warnings.Add($"?? {inventory.ProductItem?.ProdName} is now OUT OF STOCK!");
                }
                else if (willBeLowStock)
                {
                    warnings.Add($"?? {inventory.ProductItem?.ProdName} is now at LOW STOCK level ({inventory.CurrentQuantity} units remaining, minimum: {inventory.MinimumQuantity})");
                }

                return Json(new
                {
                    success = true,
                    message = $"Material consumption recorded successfully. {request.QuantityConsumed} {inventory.ProductItem?.Unit} of {inventory.ProductItem?.ProdName} consumed.",
                    warnings = warnings.Any() ? warnings : null,
                    data = new
                    {
                        consumptionId = consumption.MaterialConsumption_Id,
                        orderNumber = productOrder.OrderNumber,
                        materialName = inventory.ProductItem?.ProdName,
                        quantityConsumed = request.QuantityConsumed,
                        unit = inventory.ProductItem?.Unit,
                        previousQuantity,
                        newQuantity = inventory.CurrentQuantity,
                        minimumQuantity = inventory.MinimumQuantity,
                        isLowStock = willBeLowStock,
                        isOutOfStock = isNowOutOfStock,
                        consumptionDate = consumption.ConsumptionDate,
                        notes = request.Notes
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error consuming material: {ex.Message}" });
            }
        }

        // ============== PRODUCTION ORDERS API ==============

        /// <summary>
        /// Get all production orders with optional search and status filter
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetProductionOrders")]
        public async Task<IActionResult> GetProductionOrders(string? search = null, string? status = null)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var query = _context.ProductOrders
                    .Where(po => !po.IsArchived)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var lower = search.ToLower();
                    query = query.Where(po =>
                        po.OrderNumber.ToLower().Contains(lower) ||
                        po.ProductName.ToLower().Contains(lower));
                }

                if (!string.IsNullOrWhiteSpace(status))
                {
                    if (status.ToLower() == "completed")
                        query = query.Where(po => po.CompletedAt.HasValue);
                    else if (status.ToLower() == "active")
                        query = query.Where(po => !po.CompletedAt.HasValue);
                    else
                        query = query.Where(po => po.CurrentStatus == status);
                }

                var orders = await query
                    .OrderByDescending(po => po.CreatedAt)
                    .Select(po => new
                    {
                        orderId = po.ProdOrder_Id,
                        orderNumber = po.OrderNumber,
                        productName = po.ProductName,
                        quantity = po.Quantity,
                        dueDate = po.DueDate,
                        createdAt = po.CreatedAt,
                        currentStatus = po.CurrentStatus,
                        overallProgress = po.OverallProgress,
                        priority = po.Priority,
                        isCompleted = po.CompletedAt.HasValue,
                        completedAt = po.CompletedAt,
                        notes = po.Notes
                    })
                    .ToListAsync();

                return Json(new { success = true, data = orders });
            }
            catch (Exception ex)
            {
                var message = ex.InnerException?.Message ?? ex.Message;
                return Json(new { success = false, message = message });
            }
        }

        /// <summary>
        /// Get production order summary statistics for the dashboard stat cards
        /// </summary>
        [HttpGet]
        [Route("Manufacturer/GetProductionOrderStats")]
        public async Task<IActionResult> GetProductionOrderStats()
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var now = DateTime.UtcNow;
                var monthStart = new DateTime(now.Year, now.Month, 1);

                var active = await _context.ProductOrders
                    .CountAsync(po => !po.IsArchived && !po.CompletedAt.HasValue);

                var pending = await _context.ProductOrders
                    .CountAsync(po => !po.IsArchived && !po.CompletedAt.HasValue && po.CurrentStatus == "Design");

                var completed = await _context.ProductOrders
                    .CountAsync(po => !po.IsArchived && po.CompletedAt.HasValue);

                var monthlyTotal = await _context.ProductOrders
                    .CountAsync(po => !po.IsArchived && po.CreatedAt >= monthStart);

                return Json(new
                {
                    success = true,
                    data = new { active, pending, completed, monthlyTotal }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Create a new production order
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/CreateProductionOrder")]
        public async Task<IActionResult> CreateProductionOrder([FromBody] CreateProductionOrderDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null)
                    return Json(new { success = false, message = "Invalid request data" });

                if (request.ProductItemId <= 0)
                    return Json(new { success = false, message = "Please select a product" });

                if (request.Quantity <= 0)
                    return Json(new { success = false, message = "Quantity must be greater than 0" });

                if (request.DueDate <= DateTime.UtcNow)
                    return Json(new { success = false, message = "Due date must be in the future" });

                var product = await _context.ProductItems.FindAsync(request.ProductItemId);
                if (product == null)
                    return Json(new { success = false, message = "Product not found" });

                var count = await _context.ProductOrders.CountAsync();
                var orderNumber = $"ORD-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

                var order = new ProductOrder
                {
                    OrderNumber = orderNumber,
                    ProductName = product.ProdName,
                    Quantity = request.Quantity,
                    DueDate = request.DueDate,
                    Sales = product.UnitCost * request.Quantity,
                    Priority = request.Priority ?? "Medium",
                    Notes = request.Notes ?? string.Empty,
                    FeasibilityNotes = string.Empty,
                    CurrentStatus = "Design",
                    OverallProgress = 0,
                    CreatedAt = DateTime.UtcNow,
                    IsArchived = false
                };

                await _context.ProductOrders.AddAsync(order);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Production order created successfully",
                    data = new
                    {
                        orderId = order.ProdOrder_Id,
                        orderNumber = order.OrderNumber,
                        productName = order.ProductName,
                        quantity = order.Quantity,
                        dueDate = order.DueDate,
                        currentStatus = order.CurrentStatus
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Archive (soft-delete) a production order
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/ArchiveProductionOrder")]
        public async Task<IActionResult> ArchiveProductionOrder([FromBody] int orderId)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (orderId <= 0)
                    return Json(new { success = false, message = "Invalid order ID" });

                var order = await _context.ProductOrders.FindAsync(orderId);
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
        /// Record a stock IN or OUT transaction for a raw material from the manufacturer view
        /// </summary>
        [HttpPost]
        [Route("Manufacturer/RecordMaterialTransaction")]
        public async Task<IActionResult> RecordMaterialTransaction([FromBody] RecordMaterialTransactionDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null)
                    return Json(new { success = false, message = "Invalid request data" });

                if (request.InventoryId <= 0)
                    return Json(new { success = false, message = "Invalid inventory ID" });

                if (request.Quantity <= 0)
                    return Json(new { success = false, message = "Quantity must be greater than 0" });

                var type = request.TransactionType?.ToUpper();
                if (type != "IN" && type != "OUT")
                    return Json(new { success = false, message = "Transaction type must be IN or OUT" });

                if (string.IsNullOrWhiteSpace(request.Reason))
                    return Json(new { success = false, message = "Reason is required" });

                var inventory = await _context.Inventories
                    .Include(i => i.ProductItem)
                    .FirstOrDefaultAsync(i => i.Inventory_Id == request.InventoryId);

                if (inventory == null)
                    return Json(new { success = false, message = "Inventory item not found" });

                if (type == "OUT" && inventory.CurrentQuantity < request.Quantity)
                    return Json(new { success = false, message = $"Insufficient stock. Available: {inventory.CurrentQuantity} {inventory.ProductItem?.Unit}" });

                var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
                if (userId == 0)
                    return Json(new { success = false, message = "User not authenticated" });

                var transaction = new StockTransaction
                {
                    Inventory_Id = request.InventoryId,
                    User_Id = userId,
                    TransactionType = type,
                    Quantity = request.Quantity,
                    Reason = request.Reason,
                    TransactionDate = DateTime.UtcNow
                };

                _context.StockTransactions.Add(transaction);

                if (type == "IN")
                    inventory.CurrentQuantity += request.Quantity;
                else
                    inventory.CurrentQuantity -= request.Quantity;

                inventory.LastUpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = $"Stock {type} of {request.Quantity} {inventory.ProductItem?.Unit} recorded for {inventory.ProductItem?.ProdName}.",
                    data = new
                    {
                        transactionId = transaction.StockTrans_Id,
                        materialName = inventory.ProductItem?.ProdName,
                        transactionType = type,
                        quantity = request.Quantity,
                        newQuantity = inventory.CurrentQuantity,
                        unit = inventory.ProductItem?.Unit,
                        isLowStock = inventory.CurrentQuantity <= inventory.MinimumQuantity,
                        transactionDate = transaction.TransactionDate
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ============== SUPPLIER MANAGEMENT ==============

        [HttpGet]
        public IActionResult SupplierManagement()
        {
            if (!IsManufacturerAuthorized())
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        [Route("Manufacturer/GetSuppliers")]
        public async Task<IActionResult> GetSuppliers(string? search = null, bool includeArchived = false)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var query = _context.Suppliers.AsQueryable();

                if (!includeArchived)
                    query = query.Where(s => !s.IsArchived);

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var lower = search.ToLower();
                    query = query.Where(s =>
                        s.SupplierName.ToLower().Contains(lower) ||
                        (s.ContactPerson != null && s.ContactPerson.ToLower().Contains(lower)) ||
                        (s.Email != null && s.Email.ToLower().Contains(lower)) ||
                        (s.Phone != null && s.Phone.ToLower().Contains(lower)));
                }

                var suppliers = await query
                    .OrderByDescending(s => s.CreatedAt)
                    .Select(s => new
                    {
                        s.Supplier_Id,
                        s.SupplierName,
                        s.ContactPerson,
                        s.Email,
                        s.Phone,
                        s.Address,
                        s.City,
                        s.State,
                        s.Country,
                        s.Notes,
                        s.IsActive,
                        s.IsArchived,
                        s.ArchivedAt,
                        s.ArchivedBy,
                        s.CreatedAt,
                        s.UpdatedAt,
                        LinkedMaterialsCount = s.ProductItems.Count(pi => !pi.IsArchived)
                    })
                    .ToListAsync();

                return Json(new { success = true, data = suppliers });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [Route("Manufacturer/GetSupplier/{id}")]
        public async Task<IActionResult> GetSupplier(int id)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var supplier = await _context.Suppliers
                    .Where(s => s.Supplier_Id == id)
                    .Select(s => new
                    {
                        s.Supplier_Id,
                        s.SupplierName,
                        s.ContactPerson,
                        s.Email,
                        s.Phone,
                        s.Address,
                        s.City,
                        s.State,
                        s.Country,
                        s.Notes,
                        s.IsActive,
                        s.IsArchived,
                        s.CreatedAt,
                        s.UpdatedAt,
                        LinkedMaterials = s.ProductItems
                            .Where(pi => !pi.IsArchived)
                            .Select(pi => new
                            {
                                pi.ProductItem_Id,
                                pi.ProdName,
                                pi.Category,
                                pi.Unit,
                                pi.UnitCost
                            }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (supplier == null)
                    return Json(new { success = false, message = "Supplier not found" });

                return Json(new { success = true, data = supplier });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/CreateSupplier")]
        public async Task<IActionResult> CreateSupplier([FromBody] SupplierRequestDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (string.IsNullOrWhiteSpace(request?.SupplierName))
                    return Json(new { success = false, message = "Supplier name is required" });

                if (await _context.Suppliers.AnyAsync(s => s.SupplierName == request.SupplierName && !s.IsArchived))
                    return Json(new { success = false, message = "A supplier with this name already exists" });

                var supplier = new Supplier
                {
                    SupplierName = request.SupplierName.Trim(),
                    ContactPerson = request.ContactPerson?.Trim(),
                    Email = request.Email?.Trim(),
                    Phone = request.Phone?.Trim(),
                    Address = request.Address?.Trim(),
                    City = request.City?.Trim(),
                    State = request.State?.Trim(),
                    Country = request.Country?.Trim(),
                    Notes = request.Notes?.Trim(),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Suppliers.Add(supplier);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Supplier created successfully", data = new { supplier.Supplier_Id, supplier.SupplierName } });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPut]
        [Route("Manufacturer/UpdateSupplier/{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, [FromBody] SupplierRequestDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var supplier = await _context.Suppliers.FindAsync(id);
                if (supplier == null)
                    return Json(new { success = false, message = "Supplier not found" });

                if (string.IsNullOrWhiteSpace(request?.SupplierName))
                    return Json(new { success = false, message = "Supplier name is required" });

                if (await _context.Suppliers.AnyAsync(s => s.SupplierName == request.SupplierName && s.Supplier_Id != id && !s.IsArchived))
                    return Json(new { success = false, message = "A supplier with this name already exists" });

                supplier.SupplierName = request.SupplierName.Trim();
                supplier.ContactPerson = request.ContactPerson?.Trim();
                supplier.Email = request.Email?.Trim();
                supplier.Phone = request.Phone?.Trim();
                supplier.Address = request.Address?.Trim();
                supplier.City = request.City?.Trim();
                supplier.State = request.State?.Trim();
                supplier.Country = request.Country?.Trim();
                supplier.Notes = request.Notes?.Trim();
                supplier.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Supplier updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/ArchiveSupplier/{id}")]
        public async Task<IActionResult> ArchiveSupplier(int id)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var supplier = await _context.Suppliers.FindAsync(id);
                if (supplier == null)
                    return Json(new { success = false, message = "Supplier not found" });

                var userName = HttpContext.Session.GetString("UserFullName") ?? "Unknown";

                supplier.IsArchived = true;
                supplier.IsActive = false;
                supplier.ArchivedAt = DateTime.UtcNow;
                supplier.ArchivedBy = userName;
                supplier.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Supplier archived successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/RestoreSupplier/{id}")]
        public async Task<IActionResult> RestoreSupplier(int id)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var supplier = await _context.Suppliers.FindAsync(id);
                if (supplier == null)
                    return Json(new { success = false, message = "Supplier not found" });

                supplier.IsArchived = false;
                supplier.IsActive = true;
                supplier.ArchivedAt = null;
                supplier.ArchivedBy = null;
                supplier.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Supplier restored successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/LinkMaterialToSupplier")]
        public async Task<IActionResult> LinkMaterialToSupplier([FromBody] LinkMaterialSupplierDto request)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                if (request == null || request.ProductItem_Id <= 0 || request.Supplier_Id <= 0)
                    return Json(new { success = false, message = "Invalid request data" });

                var supplier = await _context.Suppliers.FindAsync(request.Supplier_Id);
                if (supplier == null || supplier.IsArchived)
                    return Json(new { success = false, message = "Supplier not found or archived" });

                var productItem = await _context.ProductItems.FindAsync(request.ProductItem_Id);
                if (productItem == null)
                    return Json(new { success = false, message = "Material not found" });

                productItem.Supplier_Id = request.Supplier_Id;
                productItem.Supplier = supplier.SupplierName;
                productItem.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"Material '{productItem.ProdName}' linked to supplier '{supplier.SupplierName}'" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [Route("Manufacturer/UnlinkMaterialFromSupplier/{productItemId}")]
        public async Task<IActionResult> UnlinkMaterialFromSupplier(int productItemId)
        {
            if (!IsManufacturerAuthorized())
                return Unauthorized(new { success = false, message = "Unauthorized" });

            try
            {
                var productItem = await _context.ProductItems.FindAsync(productItemId);
                if (productItem == null)
                    return Json(new { success = false, message = "Material not found" });

                productItem.Supplier_Id = null;
                productItem.Supplier = null;
                productItem.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"Supplier unlinked from material '{productItem.ProdName}'" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}

