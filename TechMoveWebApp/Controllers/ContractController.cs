using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.IO;
using System.Threading.Tasks;
using TechMoveWebApp.Data;
using TechMoveWebApp.DTOs;
using TechMoveWebApp.Models;
using System.Linq;

namespace TechMoveWebApp.Controllers
{
    [Authorize(Roles = "Admin, Staff")]
    public class ContractController : Controller
    {
        private readonly TechMoveDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ContractController(TechMoveDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult CreateContract()
        {
            // Fetch clients to populate the dropdown menu
            ViewBag.ClientList = new SelectList(_context.Clients, "Id", "Name");
            return View(new ContractCreateDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateContract(ContractCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ClientList = new SelectList(_context.Clients, "Id", "Name", dto.ClientId);
                return View(dto);
            }

            // Initialize the new contract using the properties from DTO
            var newContract = new Contract
            {
                ClientId = dto.ClientId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                ServiceLevel = dto.ServiceLevel
                // Notice we omit Status here because your model defaults it to "Draft"
            };

            if (dto.SignedAgreementFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + dto.SignedAgreementFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.SignedAgreementFile.CopyToAsync(fileStream);
                }

                
                newContract.ContractFiles.Add(new ContractFile
                {
                    
                    FilePath = uniqueFileName
                });
            }

            _context.Contracts.Add(newContract);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Contract");
        }
    }
    }
