namespace Manu_Track.Models.DTOs
{
    public class ProductionTimeTrackingRequestDto
    {
        public int ProdOrder_Id { get; set; }
        public string Stage { get; set; }
        public DateTime EstimatedStartDate { get; set; }
        public DateTime EstimatedEndDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public int EstimatedHours { get; set; }
        public int ActualHours { get; set; }
        public string DelayReason { get; set; }
    }
}
