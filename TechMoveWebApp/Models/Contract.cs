using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TechMoveWebApp.Models
{
    public class Contract
    {
        [Key]
        public int ContractId { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [RegularExpression("^(Draft|Active|Expired|On Hold)$", ErrorMessage = "Status must be Draft, Active, Expired, or On Hold.")]
        public string Status { get; set; } = "Draft";

        [Required]
        [StringLength(100)]
        public string ServiceLevel { get; set; } = string.Empty;

        [StringLength(255)]
        public string? FileName { get; set; }

        [StringLength(500)]
        public string? FilePath { get; set; }

        public virtual Client? Client { get; set; }

        public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
}