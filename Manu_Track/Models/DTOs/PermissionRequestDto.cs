namespace Manu_Track.Models.DTOs
{
    public class PermissionRequestDto
    {
        public int? Id { get; set; }
        public string PermissionName { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class PermissionResponseDto
    {
        public int Permission_Id { get; set; }
        public string PermissionName { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
