using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class UserRole
    {
        [Key]
        public int UserRole_Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int User_Id { get; set; }

        [Required]
        [ForeignKey("Role")]
        public int Role_Id { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; }
        public Role Role { get; set; }
    }
}
