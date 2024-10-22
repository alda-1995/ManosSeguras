using Microsoft.AspNetCore.Mvc;

namespace ServiciosLocales.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}