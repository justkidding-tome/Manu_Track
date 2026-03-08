namespace Manu_Track.Models.DTOs
{
    public class ProductionActivityLogDto
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string Category { get; set; }
        public string EventType { get; set; }
        public string EventDetails { get; set; }
        public string? ReferenceId { get; set; }
        public string? ReferenceType { get; set; }
        public string? UserName { get; set; }
        public string Severity { get; set; }
        public string TimeAgo { get; set; }
    }

    public class ProductionActivityLogDetailDto
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string Category { get; set; }
        public string EventType { get; set; }
        public string EventDetails { get; set; }
        public string? ReferenceId { get; set; }
        public string? ReferenceType { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? AdditionalData { get; set; }
        public string Severity { get; set; }
        public string? IPAddress { get; set; }
        public string TransactionId { get; set; }
    }

    public class LogStatisticsDto
    {
        public int TotalLogs24h { get; set; }
        public int CriticalLogs24h { get; set; }
        public int ProductionLogs { get; set; }
        public int QualityLogs { get; set; }
        public int InventoryLogs { get; set; }
        public int SystemLogs { get; set; }
    }

    public class CreateActivityLogDto
    {
        public string Category { get; set; }
        public string EventType { get; set; }
        public string EventDetails { get; set; }
        public string? ReferenceId { get; set; }
        public string? ReferenceType { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? AdditionalData { get; set; }
        public string Severity { get; set; } = "Info";
    }
}
