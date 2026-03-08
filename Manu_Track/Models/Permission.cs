using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models
{
    public class Permission
    {
        [Key]
        public int Permission_Id { get; set; }

        [Required(ErrorMessage = "Permission name is required")]
        [MaxLength(100)]
        public string PermissionName { get; set; }

        [MaxLength(255)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Module is required")]
        [MaxLength(50)]
        public string Module { get; set; }

        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
