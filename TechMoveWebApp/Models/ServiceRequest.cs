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
        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "USD amount must be greater than zero.")]
        public decimal ForeignAmount { get; set; }

        [Required]
        [Range(0.0001, double.MaxValue)]
        public decimal ExchangeRate { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Local cost must be greater than zero.")]
        public decimal LocalCost { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        [ForeignKey("ContractId")]
        public virtual Contract Contract { get; set; }
    }
}