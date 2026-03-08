namespace Manu_Track.Models.DTOs
{
    public class RecordMaterialTransactionDto
    {
        public int InventoryId { get; set; }
        public string TransactionType { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; }
    }
}
