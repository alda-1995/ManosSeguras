using Microsoft.AspNetCore.Mvc;

namespace ServiciosLocales.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
