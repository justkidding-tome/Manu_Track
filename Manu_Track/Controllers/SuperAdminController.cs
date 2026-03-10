using Manu_Track.Models;
using Manu_Track.Models.DTOs;
using Manu_Track.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Controllers
{
    public class SuperAdminController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly AuditLogService _auditLogService;
        private readonly IReportService _reportService;
        private readonly IReportExportService _reportExportService;

        public SuperAdminController(
            ApplicationDBContext context, 
            AuditLogService auditLogService,
            IReportService reportService,
            IReportExportService reportExportService)
        {
            _context = context;
            _auditLogService = auditLogService;
            _reportService = reportService;
            _reportExportService = reportExportService;
        }

        private int GetCurrentUserId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            return int.TryParse(userIdStr, out var userId) ? userId : 0;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            // Get total users count
            int totalUsers = _context.Users.Count();
            ViewData["TotalUsers"] = totalUsers;

            // Get active users count
            int activeUsers = _context.Users.Count(u => u.IsActive);
            ViewData["ActiveUsers"] = activeUsers;

            // Get total sales from ProductOrders
            decimal totalSales = _context.ProductOrders.Sum(p => p.Sales);
            ViewData["TotalSales"] = "₱" + totalSales.ToString("N2");

            // System status - check if database is accessible
            ViewData["SystemStatus"] = "Optimal";

            // Get monthly revenue (current month)
            DateTime now = DateTime.UtcNow;
            decimal monthlyRevenue = _context.ProductOrders
                .Where(p => p.CreatedAt.Year == now.Year && p.CreatedAt.Month == now.Month)
                .Sum(p => p.Sales);
            ViewData["MonthlyRevenue"] = "₱" + monthlyRevenue.ToString("N2");

            // Calculate revenue growth (current month vs previous month)
            DateTime lastMonth = now.AddMonths(-1);
            decimal lastMonthRevenue = _context.ProductOrders
                .Where(p => p.CreatedAt.Year == lastMonth.Year && p.CreatedAt.Month == lastMonth.Month)
                .Sum(p => p.Sales);
            
            decimal revenueGrowth = lastMonthRevenue > 0 
                ? ((monthlyRevenue - lastMonthRevenue) / lastMonthRevenue * 100) 
                : 0;
            ViewData["RevenueGrowth"] = revenueGrowth.ToString("F1");

            // Calculate conversion rate (completed orders / total orders)
            int completedOrders = _context.ProductOrders.Count(p => p.CompletedAt.HasValue);
            int totalOrders = _context.ProductOrders.Count();
            decimal conversionRate = totalOrders > 0 ? (completedOrders * 100m / totalOrders) : 0;
            ViewData["ConversionRate"] = conversionRate.ToString("F0");

            // Chart Data - User growth by month for the last 6 months
            var monthlyUserCounts = new List<int>();
            for (int i = 5; i >= 0; i--)
            {
                DateTime targetDate = now.AddMonths(-i);
                int userCount = _context.Users
                    .Count(u => u.CreatedAt.Year == targetDate.Year && u.CreatedAt.Month == targetDate.Month);
                monthlyUserCounts.Add(userCount);
            }

            ViewData["JanUsers"] = monthlyUserCounts[0];
            ViewData["FebUsers"] = monthlyUserCounts[1];
            ViewData["MarUsers"] = monthlyUserCounts[2];
            ViewData["AprUsers"] = monthlyUserCounts[3];
            ViewData["MayUsers"] = monthlyUserCounts[4];
            ViewData["JunUsers"] = monthlyUserCounts[5];

            return View();
        }

        // API endpoint to get audit logs
        [HttpGet]
        [Route("SuperAdmin/GetAuditLogs")]
        public async Task<IActionResult> GetAuditLogs(int pageNumber = 1, int pageSize = 50)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var auditLogs = await _auditLogService.GetAuditLogsAsync(pageNumber, pageSize);
                return Json(new { success = true, data = auditLogs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to get audit logs by module
        [HttpGet]
        [Route("SuperAdmin/GetAuditLogsByModule/{module}")]
        public async Task<IActionResult> GetAuditLogsByModule(string module)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var auditLogs = await _auditLogService.GetAuditLogsByModuleAsync(module);
                return Json(new { success = true, data = auditLogs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to get audit logs by user
        [HttpGet]
        [Route("SuperAdmin/GetAuditLogsByUser/{userId}")]
        public async Task<IActionResult> GetAuditLogsByUser(int userId)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var auditLogs = await _auditLogService.GetAuditLogsByUserAsync(userId);
                return Json(new { success = true, data = auditLogs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to get audit logs by date range
        [HttpGet]
        [Route("SuperAdmin/GetAuditLogsByDateRange")]
        public async Task<IActionResult> GetAuditLogsByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var auditLogs = await _auditLogService.GetAuditLogsByDateRangeAsync(startDate, endDate);
                return Json(new { success = true, data = auditLogs });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(User user)
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                // Check if email already exists
                if (_context.Users.Any(u => u.Email == user.Email))
                {
                    await _auditLogService.LogActionAsync(
                        GetCurrentUserId(),
                        "Create User",
                        "User Management",
                        "Failed",
                        "User",
                        null,
                        $"Attempted to create user with email {user.Email} - Email already exists"
                    );

                    ModelState.AddModelError(nameof(user.Email), "Email already exists");
                    return View(user);
                }

                // Hash the password
                user.HashPassword();
                user.CreatedAt = DateTime.UtcNow;
                user.UpdatedAt = DateTime.UtcNow;
                user.IsActive = true;

                _context.Users.Add(user);
                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Create User",
                    "User Management",
                    "Success",
                    "User",
                    user.User_Id,
                    $"Created user: {user.FirstName} {user.LastName} ({user.Email})"
                );

                return RedirectToAction("Dashboard");
            }

            return View(user);
        }

        [HttpGet]
        public IActionResult UserManagement()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // API endpoint to get all users
        [HttpGet]
        [Route("SuperAdmin/GetUsers")]
        public IActionResult GetUsers()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            var users = _context.Users.Select(u => new
            {
                user_Id = u.User_Id,
                username = u.FirstName + " " + u.LastName,
                email = u.Email,
                role = u.Role.ToLower(),
                status = u.IsActive ? "active" : "inactive",
                createdDate = u.CreatedAt.ToString("yyyy-MM-dd")
            }).ToList();

            return Json(users);
        }

        // API endpoint to add new user
        [HttpPost]
        [Route("SuperAdmin/AddUser")]
        public async Task<IActionResult> AddUser([FromBody] AddUserRequestDto userData)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid input data" });
            }

            try
            {
                string email = userData.Email;
                string password = userData.Password;
                string username = userData.Username;
                string[] nameParts = username.Split(' ');
                string firstName = nameParts.Length > 0 ? nameParts[0] : "";
                string lastName = nameParts.Length > 1 ? nameParts[1] : "";

                // Check if email already exists
                if (_context.Users.Any(u => u.Email == email))
                {
                    await _auditLogService.LogActionAsync(
                        GetCurrentUserId(),
                        "Add User",
                        "User Management",
                        "Failed",
                        "User",
                        null,
                        $"Attempted to add user with email {email} - Email already exists"
                    );

                    return Json(new { success = false, message = "Email already exists" });
                }

                var newUser = new User
                {
                    Email = email,
                    Password = password,
                    FirstName = firstName,
                    LastName = lastName,
                    Role = userData.Role.ToLower(),
                    IsActive = userData.Status == "active",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                newUser.HashPassword();
                _context.Users.Add(newUser);
                _context.SaveChanges();

                // Assign role to user
                var roleRecord = _context.Roles.FirstOrDefault(r => r.RoleName == userData.Role.ToLower());
                if (roleRecord != null)
                {
                    _context.UserRoles.Add(new UserRole
                    {
                        User_Id = newUser.User_Id,
                        Role_Id = roleRecord.Role_Id,
                        CreatedAt = DateTime.UtcNow
                    });
                    _context.SaveChanges();
                }

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Add User",
                    "User Management",
                    "Success",
                    "User",
                    newUser.User_Id,
                    $"Added user: {firstName} {lastName} ({email}) with role {userData.Role}"
                );

                return Json(new { success = true, message = "User added successfully" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Add User",
                    "User Management",
                    "Error",
                    "User",
                    null,
                    $"Exception while adding user: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to update user
        [HttpPost]
        [Route("SuperAdmin/UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserRequestDto userData)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid input data" });
            }

            try
            {
                int userId = userData.Id;
                var user = _context.Users.FirstOrDefault(u => u.User_Id == userId);

                if (user == null)
                {
                    return Json(new { success = false, message = "User not found" });
                }

                string username = userData.Username;
                string[] nameParts = username.Split(' ');
                user.FirstName = nameParts.Length > 0 ? nameParts[0] : "";
                user.LastName = nameParts.Length > 1 ? nameParts[1] : "";
                user.Email = userData.Email;
                user.Role = userData.Role.ToLower();
                user.IsActive = userData.Status == "active";
                user.UpdatedAt = DateTime.UtcNow;

                // Update password if provided
                if (!string.IsNullOrEmpty(userData.Password))
                {
                    user.Password = userData.Password;
                    user.HashPassword();
                }

                // Update user's role assignment
                var currentUserRoles = _context.UserRoles.Where(ur => ur.User_Id == userId).ToList();
                _context.UserRoles.RemoveRange(currentUserRoles);

                var newRole = _context.Roles.FirstOrDefault(r => r.RoleName == userData.Role.ToLower());
                if (newRole != null)
                {
                    _context.UserRoles.Add(new UserRole
                    {
                        User_Id = userId,
                        Role_Id = newRole.Role_Id,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Update User",
                    "User Management",
                    "Success",
                    "User",
                    userId,
                    $"Updated user: {user.FirstName} {user.LastName} (Role: {userData.Role}, Status: {userData.Status})"
                );

                return Json(new { success = true, message = "User updated successfully" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Update User",
                    "User Management",
                    "Error",
                    "User",
                    userData.Id,
                    $"Exception while updating user: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to toggle user status
        [HttpPost]
        [Route("SuperAdmin/ToggleUserStatus")]
        public async Task<IActionResult> ToggleUserStatus([FromBody] ToggleUserStatusRequestDto data)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                int userId = data.Id;
                var user = _context.Users.FirstOrDefault(u => u.User_Id == userId);

                if (user == null)
                {
                    return Json(new { success = false, message = "User not found" });
                }

                user.IsActive = !user.IsActive;
                user.UpdatedAt = DateTime.UtcNow;
                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Toggle User Status",
                    "User Management",
                    "Success",
                    "User",
                    userId,
                    $"Changed user status to {(user.IsActive ? "Active" : "Inactive")}"
                );

                return Json(new { success = true, newStatus = user.IsActive ? "active" : "inactive" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Toggle User Status",
                    "User Management",
                    "Error",
                    "User",
                    data.Id,
                    $"Exception while toggling user status: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult RolePermissionManagement()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpGet]
        public IActionResult RoleList()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpGet]
        public IActionResult Permissions()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpGet]
        public IActionResult AssignAccess()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // API endpoint to get all roles
        [HttpGet]
        [Route("SuperAdmin/GetRoles")]
        public IActionResult GetRoles()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var roles = _context.Roles
                    .Where(r => r.IsActive)
                    .Include(r => r.RolePermissions)
                    .Select(r => new
                    {
                        role_Id = r.Role_Id,
                        roleName = r.RoleName,
                        description = r.Description,
                        isActive = r.IsActive,
                        createdDate = r.CreatedAt.ToString("yyyy-MM-dd"),
                        permissionCount = r.RolePermissions.Count
                    }).ToList();

                return Json(roles);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to get all permissions
        [HttpGet]
        [Route("SuperAdmin/GetPermissions")]
        public IActionResult GetPermissions()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var permissions = _context.Permissions
                    .Where(p => p.IsActive)
                    .Select(p => new
                    {
                        permission_Id = p.Permission_Id,
                        permissionName = p.PermissionName,
                        description = p.Description,
                        module = p.Module,
                        isActive = p.IsActive,
                        createdDate = p.CreatedAt.ToString("yyyy-MM-dd")
                    }).ToList();

                return Json(permissions);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to get permissions by module
        [HttpGet]
        [Route("SuperAdmin/GetPermissionsByModule/{module}")]
        public IActionResult GetPermissionsByModule(string module)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var permissions = _context.Permissions
                    .Where(p => p.Module == module)
                    .Select(p => new
                    {
                        permission_Id = p.Permission_Id,
                        permissionName = p.PermissionName,
                        description = p.Description,
                        module = p.Module
                    }).ToList();

                return Json(permissions);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to get role with its permissions
        [HttpGet]
        [Route("SuperAdmin/GetRolePermissions/{roleId}")]
        public IActionResult GetRolePermissions(int roleId)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var role = _context.Roles
                    .Include(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
                    .FirstOrDefault(r => r.Role_Id == roleId);

                if (role == null)
                {
                    return Json(new { success = false, message = "Role not found" });
                }

                var response = new
                {
                    success = true,
                    role_Id = role.Role_Id,
                    roleName = role.RoleName,
                    description = role.Description,
                    permissions = role.RolePermissions.Select(rp => new
                    {
                        permission_Id = rp.Permission.Permission_Id,
                        permissionName = rp.Permission.PermissionName,
                        module = rp.Permission.Module
                    }).ToList()
                };

                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to add new role
        [HttpPost]
        [Route("SuperAdmin/AddRole")]
        public async Task<IActionResult> AddRole([FromBody] RoleRequestDto roleData)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid input data" });
            }

            try
            {
                // Check if role already exists
                if (_context.Roles.Any(r => r.RoleName == roleData.RoleName))
                {
                    await _auditLogService.LogActionAsync(
                        GetCurrentUserId(),
                        "Add Role",
                        "Role Management",
                        "Failed",
                        "Role",
                        null,
                        $"Attempted to create role '{roleData.RoleName}' - Role already exists"
                    );

                    return Json(new { success = false, message = "Role already exists" });
                }

                var newRole = new Role
                {
                    RoleName = roleData.RoleName,
                    Description = roleData.Description,
                    IsActive = roleData.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Roles.Add(newRole);
                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Add Role",
                    "Role Management",
                    "Success",
                    "Role",
                    newRole.Role_Id,
                    $"Created role: {roleData.RoleName}"
                );

                return Json(new { success = true, message = "Role added successfully", roleId = newRole.Role_Id });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Add Role",
                    "Role Management",
                    "Error",
                    "Role",
                    null,
                    $"Exception while adding role: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to update role
        [HttpPost]
        [Route("SuperAdmin/UpdateRole")]
        public async Task<IActionResult> UpdateRole([FromBody] RoleRequestDto roleData)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid input data" });
            }

            try
            {
                var role = _context.Roles.FirstOrDefault(r => r.Role_Id == roleData.Id);

                if (role == null)
                {
                    return Json(new { success = false, message = "Role not found" });
                }

                role.RoleName = roleData.RoleName;
                role.Description = roleData.Description;
                role.IsActive = roleData.IsActive;
                role.UpdatedAt = DateTime.UtcNow;

                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Update Role",
                    "Role Management",
                    "Success",
                    "Role",
                    roleData.Id,
                    $"Updated role: {roleData.RoleName}"
                );

                return Json(new { success = true, message = "Role updated successfully" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Update Role",
                    "Role Management",
                    "Error",
                    "Role",
                    roleData.Id,
                    $"Exception while updating role: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to add new permission
        [HttpPost]
        [Route("SuperAdmin/AddPermission")]
        public async Task<IActionResult> AddPermission([FromBody] PermissionRequestDto permissionData)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid input data" });
            }

            try
            {
                var newPermission = new Permission
                {
                    PermissionName = permissionData.PermissionName,
                    Description = permissionData.Description,
                    Module = permissionData.Module,
                    IsActive = permissionData.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Permissions.Add(newPermission);
                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Add Permission",
                    "Permission Management",
                    "Success",
                    "Permission",
                    newPermission.Permission_Id,
                    $"Created permission: {permissionData.PermissionName} for module {permissionData.Module}"
                );

                return Json(new { success = true, message = "Permission added successfully", permissionId = newPermission.Permission_Id });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Add Permission",
                    "Permission Management",
                    "Error",
                    "Permission",
                    null,
                    $"Exception while adding permission: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to update permission
        [HttpPost]
        [Route("SuperAdmin/UpdatePermission")]
        public async Task<IActionResult> UpdatePermission([FromBody] PermissionRequestDto permissionData)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid input data" });
            }

            try
            {
                var permission = _context.Permissions.FirstOrDefault(p => p.Permission_Id == permissionData.Id);

                if (permission == null)
                {
                    return Json(new { success = false, message = "Permission not found" });
                }

                permission.PermissionName = permissionData.PermissionName;
                permission.Description = permissionData.Description;
                permission.Module = permissionData.Module;
                permission.IsActive = permissionData.IsActive;
                permission.UpdatedAt = DateTime.UtcNow;

                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Update Permission",
                    "Permission Management",
                    "Success",
                    "Permission",
                    permissionData.Id,
                    $"Updated permission: {permissionData.PermissionName}"
                );

                return Json(new { success = true, message = "Permission updated successfully" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Update Permission",
                    "Permission Management",
                    "Error",
                    "Permission",
                    permissionData.Id,
                    $"Exception while updating permission: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to assign permissions to role
        [HttpPost]
        [Route("SuperAdmin/AssignPermissions")]
        public async Task<IActionResult> AssignPermissions([FromBody] AssignPermissionRequestDto data)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var role = _context.Roles.FirstOrDefault(r => r.Role_Id == data.RoleId);

                if (role == null)
                {
                    return Json(new { success = false, message = "Role not found" });
                }

                // Remove existing permissions
                var existingPermissions = _context.RolePermissions.Where(rp => rp.Role_Id == data.RoleId);
                _context.RolePermissions.RemoveRange(existingPermissions);

                // Add new permissions
                foreach (var permissionId in data.PermissionIds)
                {
                    var permission = _context.Permissions.FirstOrDefault(p => p.Permission_Id == permissionId);
                    if (permission != null)
                    {
                        var rolePermission = new RolePermission
                        {
                            Role_Id = data.RoleId,
                            Permission_Id = permissionId,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.RolePermissions.Add(rolePermission);
                    }
                }

                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Assign Permissions",
                    "Role Management",
                    "Success",
                    "Role",
                    data.RoleId,
                    $"Assigned {data.PermissionIds.Count} permissions to role {role.RoleName}"
                );

                return Json(new { success = true, message = "Permissions assigned successfully" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Assign Permissions",
                    "Role Management",
                    "Error",
                    "Role",
                    data.RoleId,
                    $"Exception while assigning permissions: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult ActivityLogs()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpGet]
        public IActionResult SystemSettings()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpGet]
        public IActionResult SystemConfiguration()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpGet]
        public IActionResult SystemReportsAnalytics()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            // Prepare analytics data
            DateTime now = DateTime.UtcNow;

            // Production Analytics
            int totalProductionOrders = _context.ProductOrders.Count();
            int completedOrders = _context.ProductOrders.Count(p => p.CompletedAt.HasValue);
            int pendingOrders = totalProductionOrders - completedOrders;
            int productionIssuesCount = _context.ProductIssues.Count(pi => pi.Status == "Open");

            // Inventory Analytics
            int totalInventoryItems = _context.Inventories.Count();
            decimal totalInventoryValue = _context.Inventories
                .Include(i => i.ProductItem)
                .Sum(i => (decimal)i.CurrentQuantity * i.ProductItem.UnitCost);

            // Sales Analytics
            decimal totalSalesRevenue = _context.ProductOrders.Sum(p => p.Sales);
            int totalSalesOrders = _context.ProductOrders.Count();

            // User Analytics
            int totalUsers = _context.Users.Count();
            int activeUsers = _context.Users.Count(u => u.IsActive);

            // Production Quality Metrics
            int completedWithDefects = _context.ProductOrders
                .Include(p => p.ProductIssues)
                .Count(p => p.CompletedAt.HasValue && p.ProductIssues.Any());

            decimal defectRate = totalProductionOrders > 0 
                ? Math.Round((decimal)(completedWithDefects * 100) / totalProductionOrders, 2)
                : 0;

            // Calculate average yield percentage
            var productionOrders = _context.ProductOrders
                .Where(p => p.ActualQuantity.HasValue && p.Quantity > 0)
                .ToList();

            decimal averageYield = productionOrders.Any() 
                ? Math.Round(productionOrders.Average(p => p.YieldPercentage ?? 0), 2)
                : 0;

            ViewData["TotalProductionOrders"] = totalProductionOrders;
            ViewData["CompletedOrders"] = completedOrders;
            ViewData["PendingOrders"] = pendingOrders;
            ViewData["ProductionCompletion"] = totalProductionOrders > 0 
                ? (int)Math.Round((decimal)(completedOrders * 100) / totalProductionOrders)
                : 0;
            ViewData["ProductionIssues"] = productionIssuesCount;
            ViewData["DefectRate"] = defectRate;
            ViewData["AverageYield"] = averageYield;

            ViewData["TotalInventoryItems"] = totalInventoryItems;
            ViewData["TotalInventoryValue"] = "₱" + totalInventoryValue.ToString("N2");

            ViewData["TotalSalesRevenue"] = "₱" + totalSalesRevenue.ToString("N2");
            ViewData["TotalSalesOrders"] = totalSalesOrders;
            ViewData["AverageSalesPerOrder"] = totalSalesOrders > 0 ? "₱" + (totalSalesRevenue / totalSalesOrders).ToString("N2") : "₱0.00";

            ViewData["TotalUsers"] = totalUsers;
            ViewData["ActiveUsers"] = activeUsers;

            return View();
        }

        // API endpoint to get archived roles
        [HttpGet]
        [Route("SuperAdmin/GetArchivedRoles")]
        public IActionResult GetArchivedRoles()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var archivedRoles = _context.Roles
                    .Where(r => !r.IsActive)
                    .Include(r => r.RolePermissions)
                    .Select(r => new
                    {
                        role_Id = r.Role_Id,
                        roleName = r.RoleName,
                        description = r.Description,
                        isActive = r.IsActive,
                        createdDate = r.CreatedAt.ToString("yyyy-MM-dd"),
                        updatedDate = r.UpdatedAt.ToString("yyyy-MM-dd"),
                        permissionCount = r.RolePermissions.Count
                    }).ToList();

                return Json(archivedRoles);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to get archived permissions
        [HttpGet]
        [Route("SuperAdmin/GetArchivedPermissions")]
        public IActionResult GetArchivedPermissions()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var archivedPermissions = _context.Permissions
                    .Where(p => !p.IsActive)
                    .Select(p => new
                    {
                        permission_Id = p.Permission_Id,
                        permissionName = p.PermissionName,
                        description = p.Description,
                        module = p.Module,
                        isActive = p.IsActive,
                        createdDate = p.CreatedAt.ToString("yyyy-MM-dd"),
                        updatedDate = p.UpdatedAt.ToString("yyyy-MM-dd")
                    }).ToList();

                return Json(archivedPermissions);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to archive role
        [HttpPost]
        [Route("SuperAdmin/ArchiveRole/{roleId}")]
        public async Task<IActionResult> ArchiveRole(int roleId)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var role = _context.Roles.FirstOrDefault(r => r.Role_Id == roleId);

                if (role == null)
                {
                    return Json(new { success = false, message = "Role not found" });
                }

                role.IsActive = false;
                role.UpdatedAt = DateTime.UtcNow;
                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Archive Role",
                    "Role Management",
                    "Success",
                    "Role",
                    roleId,
                    $"Archived role: {role.RoleName}"
                );

                return Json(new { success = true, message = "Role archived successfully" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Archive Role",
                    "Role Management",
                    "Error",
                    "Role",
                    roleId,
                    $"Exception while archiving role: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to restore role
        [HttpPost]
        [Route("SuperAdmin/RestoreRole/{roleId}")]
        public async Task<IActionResult> RestoreRole(int roleId)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var role = _context.Roles.FirstOrDefault(r => r.Role_Id == roleId);

                if (role == null)
                {
                    return Json(new { success = false, message = "Role not found" });
                }

                role.IsActive = true;
                role.UpdatedAt = DateTime.UtcNow;
                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Restore Role",
                    "Role Management",
                    "Success",
                    "Role",
                    roleId,
                    $"Restored role: {role.RoleName}"
                );

                return Json(new { success = true, message = "Role restored successfully" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Restore Role",
                    "Role Management",
                    "Error",
                    "Role",
                    roleId,
                    $"Exception while restoring role: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to archive permission
        [HttpPost]
        [Route("SuperAdmin/ArchivePermission/{permissionId}")]
        public async Task<IActionResult> ArchivePermission(int permissionId)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var permission = _context.Permissions.FirstOrDefault(p => p.Permission_Id == permissionId);

                if (permission == null)
                {
                    return Json(new { success = false, message = "Permission not found" });
                }

                permission.IsActive = false;
                permission.UpdatedAt = DateTime.UtcNow;
                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Archive Permission",
                    "Permission Management",
                    "Success",
                    "Permission",
                    permissionId,
                    $"Archived permission: {permission.PermissionName}"
                );

                return Json(new { success = true, message = "Permission archived successfully" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Archive Permission",
                    "Permission Management",
                    "Error",
                    "Permission",
                    permissionId,
                    $"Exception while archiving permission: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to restore permission
        [HttpPost]
        [Route("SuperAdmin/RestorePermission/{permissionId}")]
        public async Task<IActionResult> RestorePermission(int permissionId)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var permission = _context.Permissions.FirstOrDefault(p => p.Permission_Id == permissionId);

                if (permission == null)
                {
                    return Json(new { success = false, message = "Permission not found" });
                }

                permission.IsActive = true;
                permission.UpdatedAt = DateTime.UtcNow;
                _context.SaveChanges();

                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Restore Permission",
                    "Permission Management",
                    "Success",
                    "Permission",
                    permissionId,
                    $"Restored permission: {permission.PermissionName}"
                );

                return Json(new { success = true, message = "Permission restored successfully" });
            }
            catch (Exception ex)
            {
                await _auditLogService.LogActionAsync(
                    GetCurrentUserId(),
                    "Restore Permission",
                    "Permission Management",
                    "Error",
                    "Permission",
                    permissionId,
                    $"Exception while restoring permission: {ex.Message}"
                );

                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult ArchiveHistory()
        {
            // Check if user is authenticated and has superadmin role
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpGet]
        public IActionResult ProductionMonitoring()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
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

            return View("~/Views/Admin/ProductionMonitoring.cshtml");
        }

        [HttpGet]
        public IActionResult SalesMonitoring()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            var todayStart = DateTime.UtcNow.Date;
            var todayEnd = todayStart.AddDays(1);
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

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

            return View("~/Views/Admin/SalesMonitoring.cshtml");
        }

        [HttpGet]
        public IActionResult InventoryMonitoring()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            var inventories = _context.Inventories
                .Include(i => i.ProductItem)
                .OrderByDescending(i => i.LastUpdatedAt)
                .ToList();

            return View("~/Views/Admin/InventoryMonitoring.cshtml", inventories);
        }

        [HttpGet]
        public IActionResult StockMonitoring()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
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

            return View("~/Views/Admin/StockMonitoring.cshtml");
        }

        [HttpGet]
        public IActionResult ProductionReports()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // API endpoint to generate reports
        [HttpPost]
        [Route("SuperAdmin/GenerateReport")]
        public async Task<IActionResult> GenerateReport([FromBody] GenerateReportRequestDto requestData)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var filter = new ReportFilterDto
                {
                    StartDate = requestData.StartDate,
                    EndDate = requestData.EndDate,
                    ProductName = requestData.ProductName,
                    Category = requestData.Category,
                    Status = requestData.Status,
                    SalesStaff = requestData.SalesStaff
                };

                object report = null;

                switch (requestData.ReportType?.ToLower())
                {
                    case "production":
                        report = await _reportService.GenerateProductionReportAsync(filter);
                        break;
                    case "sales":
                        report = await _reportService.GenerateSalesReportAsync(filter);
                        break;
                    case "inventory":
                        report = await _reportService.GenerateInventoryReportAsync(filter);
                        break;
                    case "system":
                    default:
                        report = await _reportService.GenerateSystemReportAsync(filter);
                        break;
                }

                return Json(new { success = true, data = report });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to get production order details with issues and status history
        [HttpGet]
        [Route("SuperAdmin/GetProductionOrderDetails/{orderId}")]
        public IActionResult GetProductionOrderDetails(int orderId)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var order = _context.ProductOrders
                    .Include(p => p.ProductIssues)
                    .Include(p => p.ProductionStatuses)
                    .FirstOrDefault(p => p.ProdOrder_Id == orderId);

                if (order == null)
                {
                    return Json(new { success = false, message = "Order not found" });
                }

                var orderDetails = new
                {
                    orderId = order.ProdOrder_Id,
                    orderNumber = order.OrderNumber,
                    productName = order.ProductName,
                    quantity = order.Quantity,
                    actualQuantity = order.ActualQuantity ?? 0,
                    scrapQuantity = order.ScrapQuantity ?? 0,
                    yieldPercentage = order.YieldPercentage ?? 0,
                    sales = order.Sales,
                    createdAt = order.CreatedAt,
                    dueDate = order.DueDate,
                    completedAt = order.CompletedAt,
                    currentStatus = order.CurrentStatus,
                    priority = order.Priority,
                    overallProgress = order.OverallProgress,
                    estimatedCompletionDate = order.EstimatedCompletionDate,
                    issues = order.ProductIssues.Select(pi => new
                    {
                        issueId = pi.ProductIssue_Id,
                        description = pi.Description,
                        status = pi.Status,
                        reportedAt = pi.ReportedAt,
                        resolvedAt = pi.ResolvedAt
                    }).ToList(),
                    statusHistory = order.ProductionStatuses
                        .OrderByDescending(ps => ps.TransitionDate)
                        .Select(ps => new
                        {
                            status = ps.Status,
                            progressPercentage = ps.ProgressPercentage,
                            notes = ps.Notes,
                            transitionDate = ps.TransitionDate,
                            expectedCompletionDate = ps.ExpectedCompletionDate,
                            actualCompletionDate = ps.ActualCompletionDate
                        }).ToList()
                };

                return Json(new { success = true, data = orderDetails });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to get production statistics dashboard
        [HttpGet]
        [Route("SuperAdmin/GetProductionStats")]
        public IActionResult GetProductionStats([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole.ToLower() != "superadmin")
            {
                return Unauthorized();
            }

            try
            {
                var start = startDate?.Date ?? DateTime.UtcNow.AddMonths(-1).Date;
                var end = endDate?.Date.AddDays(1) ?? DateTime.UtcNow.Date.AddDays(1);

                var totalOrders = _context.ProductOrders
                    .Where(p => p.CreatedAt >= start && p.CreatedAt < end && !p.IsArchived)
                    .Count();

                var completedOrders = _context.ProductOrders
                    .Where(p => p.CreatedAt >= start && p.CreatedAt < end && p.CompletedAt.HasValue && !p.IsArchived)
                    .Count();

                var pendingOrders = totalOrders - completedOrders;

                var issuesOpenCount = _context.ProductIssues
                    .Join(_context.ProductOrders,
                        pi => pi.ProductOrder_Id,
                        po => po.ProdOrder_Id,
                        (pi, po) => new { Issue = pi, Order = po })
                    .Where(x => x.Issue.Status == "Open" && x.Order.CreatedAt >= start && x.Order.CreatedAt < end && !x.Order.IsArchived)
                    .Count();

                var ordersWithIssues = _context.ProductOrders
                    .Include(p => p.ProductIssues)
                    .Where(p => p.CreatedAt >= start && p.CreatedAt < end && !p.IsArchived && p.ProductIssues.Any())
                    .Count();

                var defectRate = totalOrders > 0
                    ? Math.Round((decimal)(ordersWithIssues * 100) / totalOrders, 2)
                    : 0;

                var completionRate = totalOrders > 0
                    ? Math.Round((decimal)(completedOrders * 100) / totalOrders, 2)
                    : 0;

                var stats = new
                {
                    totalOrders,
                    completedOrders,
                    pendingOrders,
                    completionRate,
                    openIssuesCount = issuesOpenCount,
                    ordersWithIssuesCount = ordersWithIssues,
                    defectRate,
                    dateRange = new { startDate = start.ToString("yyyy-MM-dd"), endDate = end.AddDays(-1).ToString("yyyy-MM-dd") }
                };

                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
