namespace Manu_Track.Models.DTOs
{
    public class AssignPermissionRequestDto
    {
        public int RoleId { get; set; }
        public List<int> PermissionIds { get; set; } = new List<int>();
    }
}
