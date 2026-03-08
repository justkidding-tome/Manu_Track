using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Manu_Track.Models
{
    public class ProductionStageTransition
    {
        [Key]
        public int Transition_Id { get; set; }

        [Required]
        [ForeignKey(nameof(ProductOrder))]
        public int ProdOrder_Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FromStage { get; set; }

        [Required]
        [MaxLength(50)]
        public string ToStage { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime TransitionDate { get; set; } = DateTime.UtcNow;

        [MaxLength(1000)]
        public string Notes { get; set; }

        [MaxLength(255)]
        public string TransitionedBy { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        [NotMapped]
        public virtual ProductOrder ProductOrder { get; set; }
    }
}
