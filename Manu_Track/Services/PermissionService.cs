using Manu_Track.Models;
using Microsoft.EntityFrameworkCore;

namespace Manu_Track.Services
{
    public class PermissionService
    {
        private readonly ApplicationDBContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PermissionService(ApplicationDBContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Checks if the current user has a specific permission
        /// </summary>
        public async Task<bool> HasPermissionAsync(string permissionName)
        {
            try
            {
                var userIdStr = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
                if (!int.TryParse(userIdStr, out var userId))
                {
                    return false;
                }

                var user = await _context.Users
                    .Include(u => u.Roles)
                    .ThenInclude(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
                    .FirstOrDefaultAsync(u => u.User_Id == userId);

                if (user == null)
                {
                    return false;
                }

                // Check if user has the permission through any of their roles
                return user.Roles.Any(role =>
                    role.RolePermissions.Any(rp =>
                        rp.Permission.PermissionName == permissionName &&
                        rp.Permission.IsActive
                    )
                );
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if the current user has any of the specified permissions
        /// </summary>
        public async Task<bool> HasAnyPermissionAsync(params string[] permissionNames)
        {
            foreach (var permissionName in permissionNames)
            {
                if (await HasPermissionAsync(permissionName))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Checks if the current user has all of the specified permissions
        /// </summary>
        public async Task<bool> HasAllPermissionsAsync(params string[] permissionNames)
        {
            foreach (var permissionName in permissionNames)
            {
                if (!await HasPermissionAsync(permissionName))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Gets all permissions for the current user
        /// </summary>
        public async Task<List<Permission>> GetCurrentUserPermissionsAsync()
        {
            try
            {
                var userIdStr = _httpContextAccessor.HttpContext?.Session.GetString("UserId");
                if (!int.TryParse(userIdStr, out var userId))
                {
                    return new List<Permission>();
                }

                var permissions = await _context.Users
                    .Where(u => u.User_Id == userId)
                    .SelectMany(u => u.Roles.SelectMany(r => r.RolePermissions.Select(rp => rp.Permission)))
                    .Distinct()
                    .ToListAsync();

                return permissions;
            }
            catch (Exception)
            {
                return new List<Permission>();
            }
        }

        /// <summary>
        /// Gets all permissions for a specific role
        /// </summary>
        public async Task<List<Permission>> GetRolePermissionsAsync(int roleId)
        {
            try
            {
                var permissions = await _context.RolePermissions
                    .Where(rp => rp.Role_Id == roleId)
                    .Select(rp => rp.Permission)
                    .ToListAsync();

                return permissions;
            }
            catch (Exception)
            {
                return new List<Permission>();
            }
        }

        /// <summary>
        /// Assigns a permission to a role
        /// </summary>
        public async Task<bool> AssignPermissionToRoleAsync(int roleId, int permissionId)
        {
            try
            {
                // Check if already assigned
                var exists = await _context.RolePermissions
                    .AnyAsync(rp => rp.Role_Id == roleId && rp.Permission_Id == permissionId);

                if (exists)
                {
                    return true; // Already assigned
                }

                var rolePermission = new RolePermission
                {
                    Role_Id = roleId,
                    Permission_Id = permissionId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.RolePermissions.Add(rolePermission);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Removes a permission from a role
        /// </summary>
        public async Task<bool> RemovePermissionFromRoleAsync(int roleId, int permissionId)
        {
            try
            {
                var rolePermission = await _context.RolePermissions
                    .FirstOrDefaultAsync(rp => rp.Role_Id == roleId && rp.Permission_Id == permissionId);

                if (rolePermission != null)
                {
                    _context.RolePermissions.Remove(rolePermission);
                    await _context.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
