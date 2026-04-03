using System.ComponentModel.DataAnnotations;

namespace TechMoveWebApp.DTOs
{
    public class ServiceRequestCreateDTO
    {
        [Required]
        public int ContractId { get; set; }

        [Required(ErrorMessage = "Please provide a description of the service required.")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Amount (USD)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal ForeignAmount { get; set; }
    }
}