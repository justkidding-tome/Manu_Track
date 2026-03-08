namespace Manu_Track.Models.DTOs
{
    public class RoleRequestDto
    {
        public int? Id { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class RoleResponseDto
    {
        public int Role_Id { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int PermissionCount { get; set; }
    }
}
