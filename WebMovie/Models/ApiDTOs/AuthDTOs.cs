using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models.ApiDTOs
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = null!;

        public string? FullName { get; set; }
    }

    public class AssignRoleDTO
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "RoleName is required.")]
        public string RoleName { get; set; } = null!;
    }
}
