using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TechMoveWebApp.Data;
using TechMoveWebApp.DTOs;
using TechMoveWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace TechMoveWebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly TechMoveDbContext _context;

        public AdminController(TechMoveDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ManageClients()
        {
            var allClients = await _context.Clients.ToListAsync();
            return View(allClients);
        }

        [HttpGet]
        public IActionResult CreateClient()
        {
            return View(new ClientCreateDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateClient(ClientCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var newClient = new Client
            {
                Name = dto.Name,
                ContactDetails = dto.ContactDetails,
                Region = dto.Region
            };

            _context.Clients.Add(newClient);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Admin");
        }
    }
}