using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class RolePermission
    {
        [Key]
        public int RolePermission_Id { get; set; }

        [Required]
        [ForeignKey("Role")]
        public int Role_Id { get; set; }

        [Required]
        [ForeignKey("Permission")]
        public int Permission_Id { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Role Role { get; set; }
        public Permission Permission { get; set; }
    }
}
