using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using Services.ViewModels;
using System.Security.Claims;

namespace ServiciosLocales.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IAuth auth;
        private readonly IAccount account;

        public DashboardController(IAuth auth, IAccount account)
        {
            this.auth = auth;
            this.account = account;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var responseUser = await auth.GetUserById(idUser);
            if (responseUser != null)
            {
                ViewBag.FullName = responseUser.FullName;
            }
            var responseProfile = await account.GetProfileByUserId(idUser);
            var dataProfile = new DashboardProfileViewModel()
            {
                DetailsProfileUser = responseProfile
            };
            return View(dataProfile);
        }
    }
}
