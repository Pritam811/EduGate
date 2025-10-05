using Microsoft.AspNetCore.Mvc;

namespace EduGate.Controllers
{
    public class StudentController : Controller
    {

        public IActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registration()
        {
            return View();
        }
    }
}
