using System.ComponentModel.DataAnnotations;

namespace TechMoveWebApp.DTOs
{
    public class StaffCreateDTO
    {
        [Required(ErrorMessage = "An email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}