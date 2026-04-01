using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TechMoveWebApp.Models
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Client Name is required.")]
        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(500)]
        public string ContactDetails { get; set; }

        [StringLength(100)]
        public string Region { get; set; }

        public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }
}