namespace Manu_Track.Models.DTOs
{
    public class UpdateProductionStatusRequestDto
    {
        public int ProductOrder_Id { get; set; }
        public string Status { get; set; } // Design, RawMaterial, Assembly, Testing, Packaging, Ready, Completed
        public int ProgressPercentage { get; set; }
        public string Notes { get; set; }
        public DateTime? ExpectedCompletionDate { get; set; }
    }

    public class ProductionStatusDto
    {
        public int ProductionStatus_Id { get; set; }
        public int ProductOrder_Id { get; set; }
        public string Status { get; set; }
        public int ProgressPercentage { get; set; }
        public string Notes { get; set; }
        public DateTime TransitionDate { get; set; }
        public DateTime? ExpectedCompletionDate { get; set; }
        public DateTime? ActualCompletionDate { get; set; }
    }
}
