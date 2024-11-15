using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interface;

namespace ServiciosLocales.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUser _user;
        private readonly IAccount _account;

        public UserController(IUser user, IAccount account)
        {
            _user = user;
            _account = account;
        }

        public async Task<IActionResult> Index()
        {
            var usersMember = await _user.GetUsersMember();
            return View(usersMember);
        }

        public async Task<IActionResult> DetailUser(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userDetail = await _user.GetDetailUser(id);
            if (userDetail == null)
            {
                return NotFound();
            }
            return View(userDetail);
        }

        public async Task<IActionResult> DetailProfile(string username)
        {
            if (string.IsNullOrEmpty(username)) {
                return NotFound();
            }
            var detailProfile = await _account.GetProfileByUserName(username);
            if (detailProfile == null)
            {
                return NotFound();
            }
            return View(detailProfile);
        }
    }
}