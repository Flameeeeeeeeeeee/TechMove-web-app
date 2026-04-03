using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace TechMoveWebApp.DTOs
{
    public class ContractCreateDTO
    {
        [Required]
        [Display(Name = "Client")]
        public int ClientId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        [Required]
        public string Status { get; set; }

        [Required]
        public string ServiceLevel { get; set; }

        [Required(ErrorMessage = "Please upload the signed agreement PDF.")]
        [Display(Name = "Signed Agreement (PDF)")]
        public IFormFile SignedAgreementFile { get; set; }
    }
}