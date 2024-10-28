using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using Services.ViewModels;
using System.Security.Claims;
using System.Security.Principal;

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
            var responseUserProfile = await auth.GetUserById(idUser);
            if (responseUserProfile == null)
            {
                return View("NotFound");
            }

            var detailProfile = await account.GetProfileByUserId(idUser);
            if (detailProfile != null)
            {
                responseUserProfile.DetailsProfileUser = detailProfile;
            }
            return View(responseUserProfile);
        }
    }
}
