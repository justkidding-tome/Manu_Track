namespace Manu_Track.Models.DTOs
{
    public class ConsumeRawMaterialRequestDto
    {
        public int ProductOrder_Id { get; set; }
        public int Inventory_Id { get; set; }
        public decimal QuantityConsumed { get; set; }
        public string Notes { get; set; }
    }

    public class MaterialConsumptionDto
    {
        public int MaterialConsumption_Id { get; set; }
        public int ProductOrder_Id { get; set; }
        public string OrderNumber { get; set; }
        public int Inventory_Id { get; set; }
        public string RawMaterialName { get; set; }
        public decimal QuantityConsumed { get; set; }
        public DateTime ConsumptionDate { get; set; }
        public string Notes { get; set; }
    }
}
