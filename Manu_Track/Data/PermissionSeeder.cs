using Manu_Track.Models;
using Manu_Track.Services;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Data
{
    public class PermissionSeeder
    {
        public static void SeedDefaultPermissions(ApplicationDBContext context)
        {
            try
            {
                // Dashboard Permissions
                SeedPermissionIfNotExists(context, "view_dashboard", "View Dashboard", "Dashboard");
                SeedPermissionIfNotExists(context, "view_analytics", "View Analytics", "Dashboard");

                // User Management Permissions
                SeedPermissionIfNotExists(context, "view_users", "View Users", "User Management");
                SeedPermissionIfNotExists(context, "create_user", "Create User", "User Management");
                SeedPermissionIfNotExists(context, "edit_user", "Edit User", "User Management");
                SeedPermissionIfNotExists(context, "delete_user", "Delete User", "User Management");
                SeedPermissionIfNotExists(context, "manage_user_roles", "Manage User Roles", "User Management");

                // Role Management Permissions
                SeedPermissionIfNotExists(context, "view_roles", "View Roles", "Role Management");
                SeedPermissionIfNotExists(context, "create_role", "Create Role", "Role Management");
                SeedPermissionIfNotExists(context, "edit_role", "Edit Role", "Role Management");
                SeedPermissionIfNotExists(context, "delete_role", "Delete Role", "Role Management");

                // Permission Management Permissions
                SeedPermissionIfNotExists(context, "view_permissions", "View Permissions", "Permission Management");
                SeedPermissionIfNotExists(context, "create_permission", "Create Permission", "Permission Management");
                SeedPermissionIfNotExists(context, "edit_permission", "Edit Permission", "Permission Management");
                SeedPermissionIfNotExists(context, "delete_permission", "Delete Permission", "Permission Management");
                SeedPermissionIfNotExists(context, "assign_permissions", "Assign Permissions to Roles", "Permission Management");

                // Product Management Permissions
                SeedPermissionIfNotExists(context, "view_products", "View Products", "Product Management");
                SeedPermissionIfNotExists(context, "create_product", "Create Product", "Product Management");
                SeedPermissionIfNotExists(context, "edit_product", "Edit Product", "Product Management");
                SeedPermissionIfNotExists(context, "delete_product", "Delete Product", "Product Management");

                // Inventory Permissions
                SeedPermissionIfNotExists(context, "view_inventory", "View Inventory", "Inventory");
                SeedPermissionIfNotExists(context, "manage_inventory", "Manage Inventory", "Inventory");
                SeedPermissionIfNotExists(context, "view_stock_transactions", "View Stock Transactions", "Inventory");

                // Production Permissions
                SeedPermissionIfNotExists(context, "view_production_orders", "View Production Orders", "Production");
                SeedPermissionIfNotExists(context, "create_production_order", "Create Production Order", "Production");
                SeedPermissionIfNotExists(context, "manage_production_orders", "Manage Production Orders", "Production");

                // Manufacturer Module Permissions
                SeedPermissionIfNotExists(context, "view_bill_of_materials", "View Bill of Materials", "Bill of Materials");
                SeedPermissionIfNotExists(context, "create_bill_of_materials", "Create Bill of Materials", "Bill of Materials");
                SeedPermissionIfNotExists(context, "edit_bill_of_materials", "Edit Bill of Materials", "Bill of Materials");
                SeedPermissionIfNotExists(context, "delete_bill_of_materials", "Delete Bill of Materials", "Bill of Materials");
                
                SeedPermissionIfNotExists(context, "view_raw_materials_manufacturer", "View Raw Materials", "Raw Materials");
                SeedPermissionIfNotExists(context, "manage_raw_materials", "Manage Raw Materials", "Raw Materials");
                
                SeedPermissionIfNotExists(context, "view_production_activity_logs", "View Production Activity Logs", "Production Activity Logs");
                SeedPermissionIfNotExists(context, "manage_production_activity_logs", "Manage Production Activity Logs", "Production Activity Logs");
                
                SeedPermissionIfNotExists(context, "view_quality_control", "View Quality Control", "Quality Control");
                SeedPermissionIfNotExists(context, "manage_quality_control", "Manage Quality Control", "Quality Control");
                
                SeedPermissionIfNotExists(context, "view_manufacturer_reports", "View Reports", "Manufacturer Reports");

                // Supplier Management Permissions
                SeedPermissionIfNotExists(context, "view_suppliers", "View Suppliers", "Supplier Management");
                SeedPermissionIfNotExists(context, "create_supplier", "Create Supplier", "Supplier Management");
                SeedPermissionIfNotExists(context, "edit_supplier", "Edit Supplier", "Supplier Management");
                SeedPermissionIfNotExists(context, "archive_supplier", "Archive Supplier", "Supplier Management");

                // Sales Permissions
                SeedPermissionIfNotExists(context, "view_sales_orders", "View Sales Orders", "Sales");
                SeedPermissionIfNotExists(context, "create_sales_order", "Create Sales Order", "Sales");
                SeedPermissionIfNotExists(context, "manage_sales_orders", "Manage Sales Orders", "Sales");
                SeedPermissionIfNotExists(context, "view_reports", "View Reports", "Sales");

                // Sales Dashboard Module
                SeedPermissionIfNotExists(context, "view_sales_dashboard", "View Sales Dashboard", "Sales Dashboard");

                // POS/New Sale Module
                SeedPermissionIfNotExists(context, "view_new_sale", "View New Sale (POS)", "POS");
                SeedPermissionIfNotExists(context, "create_new_sale", "Create New Sale", "POS");
                SeedPermissionIfNotExists(context, "manage_pos", "Manage POS", "POS");

                // Sales Transactions Module
                SeedPermissionIfNotExists(context, "view_sales_transactions", "View Sales Transactions", "Sales Transactions");
                SeedPermissionIfNotExists(context, "manage_sales_transactions", "Manage Sales Transactions", "Sales Transactions");

                // Receipts Module
                SeedPermissionIfNotExists(context, "view_receipts", "View Receipts", "Receipts");
                SeedPermissionIfNotExists(context, "manage_receipts", "Manage Receipts", "Receipts");

                // Returns & Refunds Module
                SeedPermissionIfNotExists(context, "view_returns_refunds", "View Returns & Refunds", "Returns & Refunds");
                SeedPermissionIfNotExists(context, "create_returns_refunds", "Create Returns & Refunds", "Returns & Refunds");
                SeedPermissionIfNotExists(context, "manage_returns_refunds", "Manage Returns & Refunds", "Returns & Refunds");

                // Daily Sales Report Module
                SeedPermissionIfNotExists(context, "view_daily_sales_report", "View Daily Sales Report", "Daily Sales Report");
                SeedPermissionIfNotExists(context, "manage_daily_sales_report", "Manage Daily Sales Report", "Daily Sales Report");

                // Audit Permissions
                SeedPermissionIfNotExists(context, "view_audit_logs", "View Audit Logs", "Audit");
                SeedPermissionIfNotExists(context, "manage_audit_settings", "Manage Audit Settings", "Audit");

                // System Permissions
                SeedPermissionIfNotExists(context, "view_system_settings", "View System Settings", "System");
                SeedPermissionIfNotExists(context, "manage_system_settings", "Manage System Settings", "System");
                SeedPermissionIfNotExists(context, "view_system_logs", "View System Logs", "System");

                // User Management Module
                SeedPermissionIfNotExists(context, "view_user_management", "View User Management", "User Management");
                SeedPermissionIfNotExists(context, "manage_user_management", "Manage User Management", "User Management");

                // Inventory Overview Module
                SeedPermissionIfNotExists(context, "view_inventory_overview", "View Inventory Overview", "Inventory Overview");
                SeedPermissionIfNotExists(context, "manage_inventory_overview", "Manage Inventory Overview", "Inventory Overview");

                // Stock Monitoring Module
                SeedPermissionIfNotExists(context, "view_stock_monitoring", "View Stock Monitoring", "Stock Monitoring");
                SeedPermissionIfNotExists(context, "manage_stock_monitoring", "Manage Stock Monitoring", "Stock Monitoring");

                // Sales Management Module
                SeedPermissionIfNotExists(context, "view_sales_management", "View Sales Management", "Sales Management");
                SeedPermissionIfNotExists(context, "manage_sales_management", "Manage Sales Management", "Sales Management");

                // Order Management Module
                SeedPermissionIfNotExists(context, "view_order_management", "View Order Management", "Order Management");
                SeedPermissionIfNotExists(context, "manage_order_management", "Manage Order Management", "Order Management");

                // Supplier Management Module
                SeedPermissionIfNotExists(context, "view_supplier_management", "View Supplier Management", "Supplier Management");
                SeedPermissionIfNotExists(context, "manage_supplier_management", "Manage Supplier Management", "Supplier Management");

                // Admin Reports Module
                SeedPermissionIfNotExists(context, "view_admin_reports", "View Admin Reports", "Admin Reports");
                SeedPermissionIfNotExists(context, "manage_admin_reports", "Manage Admin Reports", "Admin Reports");

                // Audit Logs Module (View Only)
                SeedPermissionIfNotExists(context, "view_audit_logs_module", "View Audit Logs", "Audit Logs");

                // Notifications Module
                SeedPermissionIfNotExists(context, "view_notifications", "View Notifications", "Notifications");
                SeedPermissionIfNotExists(context, "manage_notifications", "Manage Notifications", "Notifications");

                context.SaveChanges();

                // Now assign default permissions to roles
                AssignDefaultPermissionsToRoles(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding permissions: {ex.Message}");
            }
        }

        private static void SeedPermissionIfNotExists(ApplicationDBContext context, string permissionName, string displayName, string module)
        {
            if (!context.Permissions.Any(p => p.PermissionName == permissionName))
            {
                context.Permissions.Add(new Permission
                {
                    PermissionName = permissionName,
                    Description = displayName,
                    Module = module,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }

        private static void AssignDefaultPermissionsToRoles(ApplicationDBContext context)
        {
            // Get all roles and permissions
            var superAdminRole = context.Roles.FirstOrDefault(r => r.RoleName == "superadmin");
            var adminRole = context.Roles.FirstOrDefault(r => r.RoleName == "admin");
            var manufacturerRole = context.Roles.FirstOrDefault(r => r.RoleName == "manufacturer");
            var inventoryRole = context.Roles.FirstOrDefault(r => r.RoleName == "inventory");
            var salesRole = context.Roles.FirstOrDefault(r => r.RoleName == "sales");

            if (superAdminRole != null)
            {
                // SuperAdmin gets all permissions
                var allPermissions = context.Permissions.Where(p => p.IsActive).ToList();
                foreach (var permission in allPermissions)
                {
                    if (!context.RolePermissions.Any(rp => rp.Role_Id == superAdminRole.Role_Id && rp.Permission_Id == permission.Permission_Id))
                    {
                        context.RolePermissions.Add(new RolePermission
                        {
                            Role_Id = superAdminRole.Role_Id,
                            Permission_Id = permission.Permission_Id,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            if (adminRole != null)
            {
                // Admin gets most permissions except system management
                var adminPermissions = context.Permissions
                    .Where(p => p.IsActive && (
                        p.Module == "Dashboard" ||
                        p.Module == "User Management" ||
                        p.Module == "Role Management" ||
                        p.Module == "Product Management" ||
                        p.Module == "Inventory" ||
                        p.Module == "Production" ||
                        p.Module == "Sales" ||
                        p.Module == "Audit" ||
                        p.Module == "Inventory Overview" ||
                        p.Module == "Stock Monitoring" ||
                        p.Module == "Sales Management" ||
                        p.Module == "Order Management" ||
                        p.Module == "Supplier Management" ||
                        p.Module == "Admin Reports" ||
                        p.Module == "Audit Logs" ||
                        p.Module == "Notifications"
                    ))
                    .ToList();

                foreach (var permission in adminPermissions)
                {
                    if (!context.RolePermissions.Any(rp => rp.Role_Id == adminRole.Role_Id && rp.Permission_Id == permission.Permission_Id))
                    {
                        context.RolePermissions.Add(new RolePermission
                        {
                            Role_Id = adminRole.Role_Id,
                            Permission_Id = permission.Permission_Id,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            if (manufacturerRole != null)
            {
                // Manufacturer can view dashboard, manage production, and view inventory
                var manufacturerPermissions = context.Permissions
                    .Where(p => p.IsActive && (
                        p.PermissionName == "view_dashboard" ||
                        p.Module == "Production" ||
                        p.Module == "Inventory" ||
                        p.Module == "Bill of Materials" ||
                        p.Module == "Raw Materials" ||
                        p.Module == "Production Activity Logs" ||
                        p.Module == "Quality Control" ||
                        p.Module == "Manufacturer Reports" ||
                        p.Module == "Supplier Management" ||
                        p.PermissionName == "view_products"
                    ))
                    .ToList();

                foreach (var permission in manufacturerPermissions)
                {
                    if (!context.RolePermissions.Any(rp => rp.Role_Id == manufacturerRole.Role_Id && rp.Permission_Id == permission.Permission_Id))
                    {
                        context.RolePermissions.Add(new RolePermission
                        {
                            Role_Id = manufacturerRole.Role_Id,
                            Permission_Id = permission.Permission_Id,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            if (inventoryRole != null)
            {
                // Inventory can manage inventory and view products
                var inventoryPermissions = context.Permissions
                    .Where(p => p.IsActive && (
                        p.PermissionName == "view_dashboard" ||
                        p.Module == "Inventory" ||
                        p.PermissionName == "view_products"
                    ))
                    .ToList();

                foreach (var permission in inventoryPermissions)
                {
                    if (!context.RolePermissions.Any(rp => rp.Role_Id == inventoryRole.Role_Id && rp.Permission_Id == permission.Permission_Id))
                    {
                        context.RolePermissions.Add(new RolePermission
                        {
                            Role_Id = inventoryRole.Role_Id,
                            Permission_Id = permission.Permission_Id,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            if (salesRole != null)
            {
                // Sales can view dashboard, manage sales orders, view reports, and access all sales modules
                var salesPermissions = context.Permissions
                    .Where(p => p.IsActive && (
                        p.PermissionName == "view_dashboard" ||
                        p.Module == "Sales" ||
                        p.Module == "Sales Dashboard" ||
                        p.Module == "POS" ||
                        p.Module == "Sales Transactions" ||
                        p.Module == "Receipts" ||
                        p.Module == "Returns & Refunds" ||
                        p.Module == "Daily Sales Report" ||
                        p.PermissionName == "view_inventory"
                    ))
                    .ToList();

                foreach (var permission in salesPermissions)
                {
                    if (!context.RolePermissions.Any(rp => rp.Role_Id == salesRole.Role_Id && rp.Permission_Id == permission.Permission_Id))
                    {
                        context.RolePermissions.Add(new RolePermission
                        {
                            Role_Id = salesRole.Role_Id,
                            Permission_Id = permission.Permission_Id,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            context.SaveChanges();
        }
    }
}
