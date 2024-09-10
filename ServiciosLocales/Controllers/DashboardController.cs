using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using System.Security.Claims;

namespace ServiciosLocales.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IAuth auth;

        public DashboardController(IAuth auth)
        {
            this.auth = auth;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await auth.GetUserById(idUser);
            if (response != null)
            {
                ViewBag.FullName = response.FullName;
            }
            return View();
        }
    }
}
