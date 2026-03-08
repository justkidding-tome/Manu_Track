using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Manu_Track.Models.DTOs
{
    public class UpdateUserRequestDto
    {
        [Required(ErrorMessage = "User ID is required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [AllowNull]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }
    }
}
