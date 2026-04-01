using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechMoveWebApp.Models
{
    public class ServiceRequest
    {
        [Key]
        public int ServiceRequestId { get; set; }

        [Required]
        public int ContractId { get; set; }

        [Required(ErrorMessage = "Please provide a description of the service required.")]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cost must be greater than zero.")]
        public decimal Cost { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        [ForeignKey("ContractId")]
        public virtual Contract Contract { get; set; }
    }
}