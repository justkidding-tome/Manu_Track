namespace Manu_Track.Models.DTOs
{
    public class ProductDefectRequestDto
    {
        public int QC_Id { get; set; }
        public string DefectDescription { get; set; }
        public string DefectCategory { get; set; }
        public string DefectStatus { get; set; }
        public string ResolutionNotes { get; set; }
        public int DefectQuantity { get; set; }
        public string ReportedBy { get; set; }
    }
}
