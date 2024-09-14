using Microsoft.AspNetCore.Mvc;

namespace ServiciosLocales.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
