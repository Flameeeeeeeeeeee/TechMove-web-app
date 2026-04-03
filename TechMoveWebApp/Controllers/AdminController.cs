using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TechMoveWebApp.Data;
using TechMoveWebApp.DTOs;
using TechMoveWebApp.Models;

namespace TechMoveWebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly TechMoveDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(TechMoveDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> ManageStaff()
        {
            // Fetch all users assigned to the "Staff" role
            var staffMembers = await _userManager.GetUsersInRoleAsync("Staff");
            return View(staffMembers);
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
        [HttpGet]
        public IActionResult CreateStaff()
        {
            return View(new StaffCreateDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStaff(StaffCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            
            var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
            {
                
                await _userManager.AddToRoleAsync(user, "Staff");

               
                return RedirectToAction("ManageStaff", "Admin");
            }

            
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(dto);
        }
    }
}