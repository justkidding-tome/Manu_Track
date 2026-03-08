namespace Manu_Track.Models.DTOs
{
    public class CreateQualityIssueRequestDto
    {
        public int OrderId { get; set; }
        public string Description { get; set; }
        public bool IsCritical { get; set; }
        public int AffectedQuantity { get; set; }
    }
}
