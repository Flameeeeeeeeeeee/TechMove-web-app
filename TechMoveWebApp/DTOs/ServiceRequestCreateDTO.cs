using System.ComponentModel.DataAnnotations;

namespace TechMoveWebApp.DTOs
{
    public class ServiceRequestCreateDTO
    {
        [Required]
        public int ContractId { get; set; }

        [Required(ErrorMessage = "Please provide a description of the service required.")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Estimated Cost (USD)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cost must be greater than zero.")]
        public decimal Cost { get; set; }
    }
}