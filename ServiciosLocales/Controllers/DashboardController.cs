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
        [Route("dashboard")]
        public async Task<IActionResult> Index()
        {
            var responseDashboard = new DashboardProfileViewModel();
            var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var responseUserProfile = await auth.GetUserById(idUser);
            if (responseUserProfile == null)
            {
                return View("NotFound");
            }
            responseDashboard.UserProfile = responseUserProfile;
            var detailProfile = await account.GetProfileByUserName(responseUserProfile.UserName);
            if (detailProfile != null)
            {
                responseDashboard.DetailsProfileUser = detailProfile;
            }

            if (User.IsInRole("Admin"))
            {
                var listUsersNew = await account.GetUsersNewWeekend();
                responseDashboard.ListUserProfile = listUsersNew;
            }

            return View(responseDashboard);
        }
    }
}
