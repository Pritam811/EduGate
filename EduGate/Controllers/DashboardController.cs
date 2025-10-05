using Microsoft.AspNetCore.Mvc;

namespace EduGate.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult AdminDash()
        {
            return View();
        }
    }
}
