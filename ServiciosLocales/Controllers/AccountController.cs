using Microsoft.AspNetCore.Mvc;

namespace ServiciosLocales.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Profile()
        {
            return View();
        }

        public IActionResult CreateProfile()
        {
            return View();
        }
    }
}
