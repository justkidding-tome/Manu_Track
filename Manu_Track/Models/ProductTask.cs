using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class ProductTask
    {
        [Key]
        public int ProdTask_Id { get; set; }

        [Required]
        [ForeignKey("ProductOrder")]
        public int ProductOrder_Id { get; set; }

        [Required]
        [ForeignKey("User")]
        public int User_Id { get; set; }

        [Required(ErrorMessage = "Task name is required")]
        [MaxLength(255)]
        public string TaskName { get; set; }

        [Required(ErrorMessage = "Estimated duration is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Estimated duration must be at least 1 minute")]
        public int EstimatedDurationMinutes { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? StartedAt { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? CompletedAt { get; set; }

        [Range(0, 100, ErrorMessage = "Progress percentage must be between 0 and 100")]
        public int ProgressPercentage { get; set; } = 0;

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ProductOrder ProductOrder { get; set; }
        public User User { get; set; }
    }
}
