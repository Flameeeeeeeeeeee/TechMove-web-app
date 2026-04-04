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
    [Authorize(Roles = "Admin,Staff")]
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
        public async Task<IActionResult> Index(DateTime? startDateFrom, DateTime? startDateTo, string? status)
        {
            var query = _context.Contracts
                .Include(c => c.Client)
                .AsQueryable();

            if (startDateFrom.HasValue)
            {
                query = query.Where(c => c.StartDate >= startDateFrom.Value);
            }

            if (startDateTo.HasValue)
            {
                query = query.Where(c => c.StartDate <= startDateTo.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(c => c.Status == status);
            }

            var contracts = await query
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();

            ViewBag.StatusList = new SelectList(
                new[] { "Draft", "Active", "On Hold", "Expired" },
                status
            );

            ViewBag.StartDateFrom = startDateFrom?.ToString("yyyy-MM-dd");
            ViewBag.StartDateTo = startDateTo?.ToString("yyyy-MM-dd");

            return View(contracts);
        }

        [HttpGet]
        public IActionResult CreateContract()
        {
            ViewBag.ClientList = new SelectList(_context.Clients, "ClientId", "Name");
            return View(new ContractCreateDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateContract(ContractCreateDTO dto)
        {
            ViewBag.ClientList = new SelectList(_context.Clients, "ClientId", "Name", dto.ClientId);

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            if (!dto.StartDate.HasValue)
            {
                ModelState.AddModelError("StartDate", "Please select a start date.");
                return View(dto);
            }

            if (!dto.EndDate.HasValue)
            {
                ModelState.AddModelError("EndDate", "Please select an end date.");
                return View(dto);
            }

            if (dto.EndDate.Value < dto.StartDate.Value)
            {
                ModelState.AddModelError("EndDate", "End date cannot be before start date.");
                return View(dto);
            }

            if (dto.SignedAgreementFile == null || dto.SignedAgreementFile.Length == 0)
            {
                ModelState.AddModelError("SignedAgreementFile", "Please upload the signed agreement PDF.");
                return View(dto);
            }

            var extension = Path.GetExtension(dto.SignedAgreementFile.FileName).ToLower();

            if (extension != ".pdf")
            {
                ModelState.AddModelError("SignedAgreementFile", "Only PDF files are allowed.");
                return View(dto);
            }

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid() + "_" + dto.SignedAgreementFile.FileName;
            string fullFilePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(fullFilePath, FileMode.Create))
            {
                await dto.SignedAgreementFile.CopyToAsync(fileStream);
            }

            var newContract = new Contract
            {
                ClientId = dto.ClientId,
                StartDate = dto.StartDate.Value,
                EndDate = dto.EndDate.Value,
                Status = "Draft",
                ServiceLevel = dto.ServiceLevel,
                FileName = dto.SignedAgreementFile.FileName,
                FilePath = uniqueFileName
            };

            _context.Contracts.Add(newContract);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
                return NotFound();

            ViewBag.StatusList = new SelectList(
                new[] { "Draft", "Active", "On Hold", "Expired" },
                contract.Status
            );

            return View(contract);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string status)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
                return NotFound();

            var validStatuses = new[] { "Draft", "Active", "On Hold", "Expired" };

            if (!validStatuses.Contains(status))
            {
                ViewBag.StatusList = new SelectList(validStatuses, contract.Status);
                ModelState.AddModelError("status", "Invalid status.");
                return View(contract);
            }

            contract.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteContract(int id)
        {
            // Include the ServiceRequests so the controller can see them
            var contract = await _context.Contracts
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.ContractId == id);

            if (contract == null)
            {
                return NotFound();
            }

            if (contract.ServiceRequests.Any())
            {
                TempData["ErrorMessage"] = "Security Alert: Cannot delete this contract because it has existing service requests tied to it.";
                return RedirectToAction("Index");
            }

            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Contract successfully deleted.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DownloadContract(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
            {
                return NotFound("Contract not found.");
            }

            if (string.IsNullOrEmpty(contract.FilePath) || string.IsNullOrEmpty(contract.FileName))
            {
                return NotFound("No contract file is attached.");
            }

            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            string fullFilePath = Path.Combine(uploadsFolder, contract.FilePath);

            if (!System.IO.File.Exists(fullFilePath))
            {
                return NotFound("The requested contract file could not be found on the server.");
            }

            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(fullFilePath);
            return File(fileBytes, "application/pdf", contract.FileName);
        }
    }
}