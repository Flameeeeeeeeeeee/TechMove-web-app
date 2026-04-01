using System.ComponentModel.DataAnnotations;

namespace TechMoveWebApp.DTOs
{
    public class ClientCreateDTO
    {
        [Required(ErrorMessage = "Client Name is required.")]
        [StringLength(255)]
        [Display(Name = "Company/Client Name")]
        public string Name { get; set; }

        [StringLength(500)]
        [Display(Name = "Contact Information")]
        public string ContactDetails { get; set; }

        [StringLength(100)]
        public string Region { get; set; }
    }
}