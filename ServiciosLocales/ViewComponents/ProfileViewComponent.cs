using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using Services.ViewModels;
using System.Security.Claims;

namespace ServiciosLocales.ViewComponents
{
    public class ProfileViewComponent : ViewComponent
    {
        private readonly IAuth _auth;
        private readonly IAccount _account;

        public ProfileViewComponent(IAuth auth, IAccount account)
        {
            _auth = auth;
            _account = account;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var idUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var responseUserProfile = await _auth.GetUserById(idUser);
            if (responseUserProfile == null)
            {
                return View("NotFound");
            }

            var detailProfile = await _account.GetProfileByUserName(responseUserProfile.UserName);
            if (detailProfile != null)
            {
                responseUserProfile.DetailsProfileUser = detailProfile;
            }
            return View(responseUserProfile);
        }
    }
}
