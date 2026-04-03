using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TechMoveWebApp.Data;
using TechMoveWebApp.DTOs;
using TechMoveWebApp.Models;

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
        public async Task<IActionResult> Index()
        {
            // Fetch all contracts, include the linked client data, and sort newest first
            var contracts = await _context.Contracts
                .Include(c => c.Client)
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();

            return View(contracts);
        }

        [HttpGet]
        public IActionResult CreateContract()
        {
            // Updated "Id" to "ClientId" to match your Client.cs model
            ViewBag.ClientList = new SelectList(_context.Clients, "ClientId", "Name");
            return View(new ContractCreateDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateContract(ContractCreateDTO dto)
        {
            
            if (!ModelState.IsValid)
            {
                // Must also update it here so the page doesn't crash if validation fails!
                ViewBag.ClientList = new SelectList(_context.Clients, "ClientId", "Name", dto.ClientId);
                return View(dto);
            }

            var newContract = new Contract
            {
                ClientId = dto.ClientId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                ServiceLevel = dto.ServiceLevel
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
        [HttpGet]
        public IActionResult DownloadContract(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return NotFound("Filename not provided.");
            }

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            string filePath = Path.Combine(uploadsFolder, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("The requested contract file could not be found on the server.");
            }

            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/pdf", fileName);
        }
    }
}