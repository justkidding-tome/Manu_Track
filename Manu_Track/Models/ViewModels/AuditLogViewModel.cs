using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.ViewModels
{
    public class AuditLogViewModel
    {
        public int Audit_Id { get; set; }

        public int Id => Audit_Id;

        public int User_Id { get; set; }

        public string UserName { get; set; }

        [MaxLength(100)]
        public string Action { get; set; }

        [MaxLength(100)]
        public string Module { get; set; }

        [MaxLength(100)]
        public string EntityType { get; set; }

        public int? EntityId { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }

        [MaxLength(1000)]
        public string Details { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Timestamp { get; set; }

        [MaxLength(50)]
        public string IPAddress { get; set; }
    }
}
