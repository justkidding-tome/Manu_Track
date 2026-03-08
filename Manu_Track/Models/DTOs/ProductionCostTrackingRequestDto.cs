namespace Manu_Track.Models.DTOs
{
    public class ProductionCostTrackingRequestDto
    {
        public int ProdOrder_Id { get; set; }
        public decimal MaterialCost { get; set; }
        public decimal LaborCost { get; set; }
        public decimal OverheadCost { get; set; }
        public decimal BudgetedCost { get; set; }
        public int LaborHours { get; set; }
        public decimal LaborRate { get; set; }
        public string Notes { get; set; }
    }
}
