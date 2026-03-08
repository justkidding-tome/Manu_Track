namespace Manu_Track.Models.DTOs
{
    public class SupplierRequestDto
    {
        public string SupplierName { get; set; }
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Notes { get; set; }
    }

    public class LinkMaterialSupplierDto
    {
        public int ProductItem_Id { get; set; }
        public int Supplier_Id { get; set; }
    }
}
