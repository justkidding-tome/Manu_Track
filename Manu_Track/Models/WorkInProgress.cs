using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class WorkInProgress
    {
        [Key]
        public int WIP_Id { get; set; }

        [Required]
        [ForeignKey(nameof(ProductOrder))]
        public int ProdOrder_Id { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int QuantityInProgress { get; set; }

        [Required]
        [MaxLength(50)]
        public string CurrentStage { get; set; }

        [Range(0, 100)]
        public int CompletionPercentage { get; set; } = 0;

        [MaxLength(1000)]
        public string Notes { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime StartedDate { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? ExpectedCompletionDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? CompletedDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [DataType(DataType.DateTime)]
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        [NotMapped]
        public virtual ProductOrder ProductOrder { get; set; }
    }
}
