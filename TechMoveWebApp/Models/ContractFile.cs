using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechMoveWebApp.Models
{
    public class ContractFile
    {
        [Key]
        public int FileId { get; set; }

        [Required]
        public int ContractId { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; }

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;

        [ForeignKey("ContractId")]
        public virtual Contract Contract { get; set; }
    }
}