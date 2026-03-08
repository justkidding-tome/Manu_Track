using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models
{
    public class Role
    {
        [Key]
        public int Role_Id { get; set; }

        [Required(ErrorMessage = "Role name is required")]
        [MaxLength(50)]
        public string RoleName { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
