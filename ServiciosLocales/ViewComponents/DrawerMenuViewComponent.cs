using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using Services.ViewModels;
using System.Security.Claims;

namespace ServiciosLocales.ViewComponents
{
    public class DrawerMenuViewComponent : ViewComponent
    {
        private readonly IAuth _auth;

        public DrawerMenuViewComponent(IAuth auth, IAccount account)
        {
            _auth = auth;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var idUser = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var responseUserProfile = await _auth.GetUserById(idUser);
            if (string.IsNullOrEmpty(idUser))
            {
                return View("NotFound");
            }

            var firstLetter = responseUserProfile?.FullName != null ? responseUserProfile.FullName[0].ToString(): string.Empty;

            var drawerViewModel = new DrawerMenuViewModel
            {
                FirstLetter = firstLetter,
                FullName = responseUserProfile?.FullName != null ? responseUserProfile.FullName : ""
            };
            return View(drawerViewModel);
        }
    }
}
