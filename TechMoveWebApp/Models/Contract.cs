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

        [StringLength(100)]
        public string ServiceLevel { get; set; }

        public virtual Client Client { get; set; }

        public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

        public virtual ICollection<ContractFile> ContractFiles { get; set; } = new List<ContractFile>();
    }
}