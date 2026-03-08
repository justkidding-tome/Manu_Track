using System.ComponentModel.DataAnnotations;

namespace Manu_Track.Models.DTOs
{
    public class ToggleUserStatusRequestDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int Id { get; set; }
    }
}
