using Microsoft.AspNetCore.Mvc;

namespace TechMoveWebApp.Controllers
{
    public class StaffController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
