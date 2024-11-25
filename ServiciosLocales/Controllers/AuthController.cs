using DB.Helpers;
using DB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Services.Interface;
using Services.ViewModels;
using System.Security.Claims;

namespace ServiciosLocales.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuth auth;
        private readonly IEmailSender emailSender;
        public AuthController(IAuth auth, IEmailSender emailSender)
        {
            this.auth = auth;
            this.emailSender = emailSender;
        }

        [HttpGet]
        [Route("iniciar-sesion")]
        public IActionResult Login(string? returnUrl = null, string error = null)
        {
            if (error == "cancelled")
            {
                TempData["ErrorGlobal"] = "El proceso de inicio de sesión fue cancelado.";
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [Route("iniciar-sesion")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserAuthViewModel userAuth)
        {
            if (ModelState.IsValid)
            {
                var result = await auth.SignIn(userAuth);
                if (!result.result)
                {
                    ModelState.AddModelError("", result.message);
                    return View("Login", userAuth);
                }
                TempData["SuccessGlobal"] = "Inicio de sesión exitoso.";
                return RedirectToAction("Index", "Dashboard");
            }
            ModelState.AddModelError("", "Lo campos son inválidos.");
            return View("Login", userAuth);
        }

        [Route("registro")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [Route("registro")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterAuthViewModel registerAuth)
        {
            if (ModelState.IsValid)
            {
                if (!registerAuth.AcceptTerms)
                {
                    ModelState.AddModelError("", "Por favor acepta los términos y condiciones.");
                    return View("Register", registerAuth);
                }
                if (!registerAuth.IsOver18Confirmed)
                {
                    ModelState.AddModelError("", "Para registrarte, es necesario que seas mayor de edad.");
                    return View("Register", registerAuth);
                }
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

        [HttpPost]
        [AllowAnonymous]
        public IActionResult SignInExternal(string provider, string? returnUrl = null)
        {
            var urlRedirection = Url.Action("SignInExternalCallback", "Auth", new { ReturnUrl = returnUrl });
            var properties = auth.ConfigExternalAuth(provider, urlRedirection);
            return Challenge(properties, provider);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> SignInExternalCallback(string? returnUrl = null, string? remoteError = null)
        {
            if (remoteError != null)
            {
                ModelState.AddModelError(string.Empty, $"Error en el proveedor externo: {remoteError}");
                return View(nameof(Login));
            }

            var info = await auth.GetExternalInfoSocial();
            if (info == null)
            {
                return RedirectToAction(nameof(Login));
            }
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);

            var responseSignInExternal = await auth.SignInOrRegisterExternalSocial(info, email, false, false);
            if (!responseSignInExternal.result)
            {
                ModelState.AddModelError(string.Empty, responseSignInExternal.message);
                return View(nameof(Login));
            }
            return LocalRedirect(returnUrl ?? "/dashboard");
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

        [HttpGet]
        [Route("recuperar-contrasena")]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [Route("recuperar-contrasena")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel forgotPassword)
        {
            if (ModelState.IsValid)
            {
                var tokenResponse = await auth.GenerateResetPasswordToken(forgotPassword.Email);
                if (!tokenResponse.result)
                {
                    ModelState.AddModelError("", tokenResponse.message);
                    return View("ForgotPassword", forgotPassword);
                }
                var callbackUrl = Url.Action("ResetPassword", "Auth", new { tokenResponse.token, email = forgotPassword.Email }, protocol: HttpContext.Request.Scheme);
                var textMessage = $"Por favor restablezca su contraseña haciendo <a href='{callbackUrl}'>clic aquí</a>.";
                var responseEmailSend = await emailSender.SendEmailAsync(forgotPassword.Email, "Restablecer contraseña | Manos comprometidas", textMessage);
                if (!responseEmailSend.result)
                {
                    ModelState.AddModelError("", responseEmailSend.message);
                    return View("ForgotPassword", forgotPassword);
                }
                TempData["SuccessMessage"] = "Se envio el correo para restablecer la contraseña.";
                return RedirectToAction("Login", "Auth");
            }
            ModelState.AddModelError("", "Lo campos son inválidos.");
            return View("ForgotPassword", forgotPassword);
        }

        [HttpGet]
        [Route("restablecer-contrasena")]
        public IActionResult ResetPassword(string? token = null, string? email = null)
        {
            if (token == null)
            {
                return BadRequest("Un token es necesario para restablecer la contraseña.");
            }
            var model = new ResetPasswordViewModel { Token = token, Email = email };
            return View(model);
        }

        [HttpPost]
        [Route("restablecer-contrasena")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel resetPassword)
        {
            if (ModelState.IsValid)
            {
                var response = await auth.ResetPassword(resetPassword);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("ResetPassword", resetPassword);
                }
                TempData["SuccessMessage"] = "Se restablecio correctamente la contraseña.";
                return RedirectToAction("Login", "Auth");
            }
            return View("ResetPassword", resetPassword);
        }

        [HttpGet]
        [Authorize]
        [Route("cambiar-contrasena")]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        [Route("cambiar-contrasena")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(PasswordChangeViewModel passwordChange)
        {
            if (ModelState.IsValid)
            {
                var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var response = await auth.PasswordChange(passwordChange, idUser);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("ChangePassword", passwordChange);
                }
                TempData["SuccessMessage"] = "Se cambio correctamente la contraseña.";
                return RedirectToAction("AccountManage", "Account");
            }
            return View("ChangePassword", passwordChange);
        }
    }
}
