using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using Services.ViewModels;

namespace ServiciosLocales.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuth auth;

        public AuthController(IAuth auth)
        {
            this.auth = auth;
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(UserAuthViewModel userAuth)
        {
            if (ModelState.IsValid)
            {
                var result = await auth.SignIn(userAuth);
                if (!result.result)
                {
                    ModelState.AddModelError("", result.message);
                    return View("Register", userAuth);
                }
                TempData["SuccessGlobal"] = "Inicio de sesión exitoso.";
                return RedirectToAction("Index", "Dashboard");
            }
            ModelState.AddModelError("", "Lo campos son inválidos.");
            return View("Login", userAuth);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterUser(RegisterAuthViewModel registerAuth)
        {
            if (ModelState.IsValid)
            {
                var result = await auth.RegisterUser(registerAuth);
                if (!result.result)
                {
                    ModelState.AddModelError("", result.message);
                    return View("Register", registerAuth);
                }
                TempData["SuccessMessage"] = "Registro exitoso. Ahora puedes iniciar sesión.";
                return RedirectToAction("Login", "Auth");
            }
            ModelState.AddModelError("", "Lo campos son inválidos.");
            return View("Register", registerAuth);
        }

        public async Task<IActionResult> SignOutUser()
        {
            var response = await auth.Logout();
            if (!response.result)
            {
                TempData["ErrorGlobal"] = "Error al cerrar sesión. Inténtalo de nuevo.";
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
