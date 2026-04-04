using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechMoveWebApp.Data;
using TechMoveWebApp.DTOs;
using TechMoveWebApp.Models;
using TechMoveWebApp.Services;

namespace TechMoveWebApp.Controllers
{
    [Authorize(Roles = "Staff")]
    public class ServiceRequestController : Controller
    {
        private readonly TechMoveDbContext _context;
        private readonly ExchangeRateService _exchangeRateService;

        public ServiceRequestController(
            TechMoveDbContext context,
            ExchangeRateService exchangeRateService)
        {
            _context = context;
            _exchangeRateService = exchangeRateService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var requests = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c.Client)
                .OrderByDescending(sr => sr.ServiceRequestId)
                .ToListAsync();

            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadContractDropdown();
            return View(new ServiceRequestCreateDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequestCreateDTO dto)
        {
            await LoadContractDropdown(dto.ContractId);

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.ContractId == dto.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("ContractId", "Selected contract was not found.");
                return View(dto);
            }

            if (contract.Status != "Active")
            {
                ModelState.AddModelError("ContractId", "Service requests can only be created for active contracts.");
                return View(dto);
            }

            decimal exchangeRate;

            try
            {
                // Change this line if your service method has a different name
                exchangeRate = await _exchangeRateService.GetExchangeRateAsync("USD", "ZAR");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not retrieve the exchange rate at this time.");
                return View(dto);
            }

            var localCost = dto.ForeignAmount * exchangeRate;

            var serviceRequest = new ServiceRequest
            {
                ContractId = dto.ContractId,
                Description = dto.Description,
                ForeignAmount = dto.ForeignAmount,
                ExchangeRate = exchangeRate,
                LocalCost = Math.Round(localCost, 2),
                Status = "Pending"
            };

            _context.ServiceRequests.Add(serviceRequest);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditStatus(int id)
        {
            var request = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(sr => sr.ServiceRequestId == id);

            if (request == null)
            {
                return NotFound();
            }

            ViewBag.StatusList = new SelectList(
                new[] { "Pending", "In Progress", "Completed" },
                request.Status
            );

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditStatus(int id, string status)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            var validStatuses = new[] { "Pending", "In Progress", "Completed" };

            if (!validStatuses.Contains(status))
            {
                ViewBag.StatusList = new SelectList(validStatuses, request.Status);
                ModelState.AddModelError("status", "Invalid status selected.");
                return View(request);
            }

            request.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var serviceRequest = await _context.ServiceRequests.FindAsync(id);
            if (serviceRequest == null)
            {
                return NotFound();
            }

            if (serviceRequest.Status != "Pending")
            {
                TempData["ErrorMessage"] = "Security Alert: You can only delete Service Requests that are still Pending. Active or Completed jobs must be retained for financial auditing.";
                return RedirectToAction("Index");
            }

            _context.ServiceRequests.Remove(serviceRequest);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Service request successfully deleted.";
            return RedirectToAction("Index");
        }
        private async Task LoadContractDropdown(int? selectedContractId = null)
        {
            var activeContracts = await _context.Contracts
                .Include(c => c.Client)
                .Where(c => c.Status == "Active")
                .OrderBy(c => c.ContractId)
                .ToListAsync();

            var items = activeContracts.Select(c => new
            {
                c.ContractId,
                DisplayText = $"Contract #{c.ContractId} - {c.Client.Name}"
            });

            ViewBag.ContractList = new SelectList(items, "ContractId", "DisplayText", selectedContractId);
        }
    }
}