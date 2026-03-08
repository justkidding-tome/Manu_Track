namespace Manu_Track.Models.DTOs
{
    public class CreateTaskRequestDto
    {
        public int OrderId { get; set; }
        public int? EstimatedMinutes { get; set; }
        public string TaskName { get; set; }
    }
}
