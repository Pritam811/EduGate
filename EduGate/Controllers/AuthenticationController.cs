using Microsoft.AspNetCore.Mvc;

namespace EduGate.Controllers
{
    public class AuthenticationController : Controller
    {
        public IActionResult AdminLogIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AdminLogIn(string pass)
        {
            if (pass == "0987654")
            {
                return RedirectToAction("AdminDash");
            }
            else
            {
                ViewBag.Error = "Wrong Pass";
                return View();
            }

        }
    }
}
