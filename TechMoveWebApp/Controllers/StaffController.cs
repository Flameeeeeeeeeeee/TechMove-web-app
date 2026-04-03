using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TechMoveWebApp.Controllers
{
    [Authorize(Roles = "Staff")]
    public class StaffController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}