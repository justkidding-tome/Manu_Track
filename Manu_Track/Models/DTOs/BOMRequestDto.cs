namespace Manu_Track.Models.DTOs
{
    public class CreateBOMRequestDto
    {
        public int ProductItem_Id { get; set; }
        public int RawMaterial_Id { get; set; }
        public decimal QuantityRequired { get; set; }
        public string Unit { get; set; }
        public string Notes { get; set; }
        public string Version { get; set; } = "1.0";
        public string Status { get; set; } = "Draft";
        public DateTime? EffectiveDate { get; set; }
    }

    public class UpdateBOMRequestDto
    {
        public int BOM_Id { get; set; }
        public int? RawMaterial_Id { get; set; }
        public decimal? QuantityRequired { get; set; }
        public string Unit { get; set; }
        public string Notes { get; set; }
        public string Version { get; set; }
        public string Status { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class ActivateBOMRequestDto
    {
        public int BOM_Id { get; set; }
        public string ApprovedBy { get; set; }
    }

    public class DeactivateBOMRequestDto
    {
        public int BOM_Id { get; set; }
        public string Reason { get; set; }
    }

    public class ArchiveBOMRequestDto
    {
        public int BOM_Id { get; set; }
        public string Reason { get; set; }
    }

    public class BOMDto
    {
        public int BOM_Id { get; set; }
        public int ProductItem_Id { get; set; }
        public string ProductName { get; set; }
        public int RawMaterial_Id { get; set; }
        public string RawMaterialName { get; set; }
        public decimal QuantityRequired { get; set; }
        public string Unit { get; set; }
        public string Notes { get; set; }
        public string Version { get; set; }
        public string Status { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class BOMWithComponentsDto
    {
        public int ProductItem_Id { get; set; }
        public string ProductName { get; set; }
        public string Version { get; set; }
        public string Status { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public List<BOMComponentDto> Components { get; set; }
        public decimal TotalCost { get; set; }
    }

    public class BOMComponentDto
    {
        public int BOM_Id { get; set; }
        public int RawMaterial_Id { get; set; }
        public string RawMaterialName { get; set; }
        public string Category { get; set; }
        public decimal QuantityRequired { get; set; }
        public string Unit { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public string Notes { get; set; }
    }

    public class MaterialRequirementDto
    {
        public int ProductOrder_Id { get; set; }
        public string OrderNumber { get; set; }
        public int ProductItem_Id { get; set; }
        public string ProductName { get; set; }
        public int QuantityToProduce { get; set; }
        public List<MaterialRequirementItemDto> Materials { get; set; }
        public decimal TotalCost { get; set; }
        public bool AllMaterialsAvailable { get; set; }
    }

    public class MaterialRequirementItemDto
    {
        public int RawMaterial_Id { get; set; }
        public string RawMaterialName { get; set; }
        public decimal RequiredPerUnit { get; set; }
        public decimal TotalRequired { get; set; }
        public decimal Available { get; set; }
        public decimal Shortage { get; set; }
        public string Unit { get; set; }
        public bool IsSufficient { get; set; }
    }
}
