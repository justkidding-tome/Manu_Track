namespace Manu_Track.Models.DTOs
{
    public class QualityControlRequestDto
    {
        public int ProdOrder_Id { get; set; }
        public string InspectionType { get; set; }
        public string InspectionStatus { get; set; }
        public string InspectionNotes { get; set; }
        public bool PassedQC { get; set; }
        public string InspectedBy { get; set; }
        public int DefectPercentage { get; set; }
    }
}
