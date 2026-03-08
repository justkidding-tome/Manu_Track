using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.ViewModels
{
    public class ProductTaskViewModel
    {
        public int ProdTask_Id { get; set; }

        public int ProductOrder_Id { get; set; }

        public int User_Id { get; set; }

        [Required(ErrorMessage = "Task name is required")]
        [MaxLength(255)]
        public string TaskName { get; set; }

        [Required(ErrorMessage = "Estimated duration is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Estimated duration must be at least 1 minute")]
        public int EstimatedDurationMinutes { get; set; }

        public string AssignedTo { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? StartedAt { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? CompletedAt { get; set; }

        [Range(0, 100, ErrorMessage = "Progress percentage must be between 0 and 100")]
        public int ProgressPercentage { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public string OrderNumber { get; set; }
    }
}
