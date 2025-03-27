using DB.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Interface;
using Services.ViewModels;
using System.Security.Claims;

namespace ServiciosLocales.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IAccount _account;
        private readonly IAuth _auth;
        private readonly ICategory _category;
        private readonly ISocial _social;
        private readonly IMunicipalitie _municipalitie;
        private readonly IEmailSender _emailSender;

        public AccountController(IAccount account, ICategory category, IAuth auth, ISocial social, IMunicipalitie municipalitie, IEmailSender emailSender)
        {
            _account = account;
            _category = category;
            _auth = auth;
            _social = social;
            _municipalitie = municipalitie;
            _emailSender = emailSender;
        }

        [HttpGet]
        [Route("administrar-cuenta")]
        public async Task<IActionResult> AccountManage()
        {
            var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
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

        [HttpGet]
        [Route("crear-perfil")]
        public async Task<IActionResult> CreateProfile(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return NotFound();
            }

            var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var responseUserProfile = await _auth.GetUserById(idUser);
            if (responseUserProfile == null)
            {
                return View("NotFound");
            }

            ViewData["Username"] = username;
            var profileData = new ProfileViewModel();
            profileData.ProfileName = responseUserProfile.FullName;
            var responseListCategory = await _category.GetCategoriesByActive(true);
            ViewBag.Categories = new SelectList(responseListCategory, "Id", "Name");
            var responseMuni = await _municipalitie.GetAllSMunicipalitiesByActive(true, "pue");
            ViewBag.Municipalities = new SelectList(responseMuni, "Id", "Name");
            return View(profileData);
        }

        [HttpPost]
        [Route("crear-perfil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProfile(ProfileViewModel profileView, string username)
        {
            var responseListCategory = await _category.GetCategoriesByActive(true);
            ViewBag.Categories = new SelectList(responseListCategory, "Id", "Name");
            var responseMuni = await _municipalitie.GetAllSMunicipalitiesByActive(true, "pue");
            ViewBag.Municipalities = new SelectList(responseMuni, "Id", "Name");
            ViewData["Username"] = username;

            if (ModelState.IsValid)
            {
                var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var response = await _account.AddProfileMember(profileView, idUser);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("CreateProfile", profileView);
                }
                var responseUpdateUser = await _auth.UpdateUserInfo(profileView.ProfileName, profileView.PhoneNumber, username);
                if (!responseUpdateUser.result)
                {
                    ModelState.AddModelError("", responseUpdateUser.message);
                    return View("CreateProfile", profileView);
                }
                TempData["SuccessGlobal"] = "Se creo tu perfil correctamente.";
                return RedirectToAction("UploadProfileImage", "Account");
            }
            ModelState.AddModelError("", "Completa los campos requeridos.");
            return View("CreateProfile", profileView);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> DetailProfile(string? username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return NotFound();
            }
            var detailProfile = await _account.GetProfileByUserName(username);
            if (detailProfile == null)
            {
                return NotFound();
            }
            ViewBag.Username = username;
            return View(detailProfile);
        }

        [Route("subir-foto-perfil")]
        public IActionResult UploadProfileImage()
        {
            return View();
        }

        [Route("actualizar-foto-perfil")]
        public IActionResult ChangeImageProfile()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateImageProfile(ProfileImageViewModel profileImage)
        {
            if (ModelState.IsValid)
            {
                var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var imgData = FileImageHelper.ConvertImageToByte(profileImage.ImageFile);
                var response = await _account.UpdateImage(imgData, idUser);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("UploadProfileImage", profileImage);
                }
                TempData["SuccessGlobal"] = "Se subió tu imagen del perfil correctamente.";
                return RedirectToAction("Index", "Dashboard");
            }
            return View("UploadProfileImage", profileImage);
        }

        [HttpGet]
        [Route("actualizar-perfil")]
        public async Task<IActionResult> UpdateProfile(string? username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return NotFound();
            }

            var responseUserProfile = await _account.GetProfileByUserName(username);
            if (responseUserProfile == null)
            {
                return View("NotFound");
            }
            var profileData = new ProfileViewModel
            {
                ProfileName = responseUserProfile.ProfileName,
                Address = responseUserProfile.Address,
                CategoryId = responseUserProfile.CategoryId,
                Description = responseUserProfile.Description,
                Locality = responseUserProfile.Locality,
                MaxPrice = responseUserProfile.MaxPrice,
                MinPrice = responseUserProfile.MinPrice,
                PhoneNumber = responseUserProfile.PhoneNumber,
                ShowAddressPublicly = responseUserProfile.ShowAddressPublicly,
                ShowPhoneNumberPublicly = responseUserProfile.ShowPhoneNumberPublicly,
                MunicipalitieId = responseUserProfile.MunicipalitieId
            };
            ViewData["Username"] = username;
            var responseListCategory = await _category.GetAllCategories();
            ViewBag.Categories = new SelectList(responseListCategory, "Id", "Name");
            var responseMuni = await _municipalitie.GetAllSMunicipalitiesByActive(true, "pue");
            ViewBag.Municipalities = new SelectList(responseMuni, "Id", "Name");
            return View(profileData);
        }

        [HttpPost]
        [Route("actualizar-perfil")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ProfileViewModel profileView, string username)
        {
            ViewData["Username"] = username;
            var responseListCategory = await _category.GetAllCategories();
            ViewBag.Categories = new SelectList(responseListCategory, "Id", "Name");
            var responseMuni = await _municipalitie.GetAllSMunicipalitiesByActive(true, "pue");
            ViewBag.Municipalities = new SelectList(responseMuni, "Id", "Name");
            if (ModelState.IsValid)
            {
                var response = await _account.UpdateProfileMember(profileView, username);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("UpdateProfile", profileView);
                }
                var responseUpdateUser = await _auth.UpdateUserInfo(profileView.ProfileName, profileView.PhoneNumber, username);
                if (!responseUpdateUser.result)
                {
                    ModelState.AddModelError("", responseUpdateUser.message);
                    return View("UpdateProfile", profileView);
                }
                TempData["SuccessGlobal"] = "Se actualizo tu perfil correctamente.";
                return RedirectToAction("AccountManage", "Account");
            }
            ModelState.AddModelError("", "Completa los campos requeridos.");
            return View("UpdateProfile", profileView);
        }

        [Route("administrar-redes-sociales")]
        public async Task<IActionResult> SocialsProfile(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }
            var socialList = new List<SocialViewModel>
            {
                new SocialViewModel { Platform = "Facebook" },
                new SocialViewModel { Platform = "Twitter" },
                new SocialViewModel { Platform = "Instagram" }
            };
            var listSocials = await _social.GetSocialsProfile(id.Value);
            if (listSocials.Any())
            {
                socialList = listSocials;
            }
            ViewData["Id"] = id;
            return View(socialList);
        }

        [HttpPost]
        [Route("administrar-redes-sociales")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SocialsProfile(List<SocialViewModel> listSocials, int idProfile)
        {
            ViewData["Id"] = idProfile;
            if (ModelState.IsValid)
            {
                var response = await _social.UpdateOrCreateListSocials(listSocials, idProfile);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("SocialsProfile", listSocials);
                }
                TempData["SuccessGlobal"] = "Se guardo tus redes sociales correctamente.";
                return RedirectToAction("AccountManage", "Account");
            }
            ModelState.AddModelError("", "Completa los campos requeridos.");
            return View("SocialsProfile", listSocials);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DisabledOrActiveAccount(bool isActiveAccount, string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return NotFound();
            }

            var response = await _account.UpdateStatusProfile(isActiveAccount, username);
            if (!response.result)
            {
                TempData["ErrorGlobal"] = response.message;
                return RedirectToAction("AccountManage", "Account");
            }
            var wordActive = (isActiveAccount) ? "habilito" : "deshabilito";
            TempData["SuccessGlobal"] = $"Se {wordActive} tu cuenta correctamente.";
            return RedirectToAction("AccountManage", "Account");
        }


        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> SendReportProfile(ReportProfileViewModel reportProfileView)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Por favor verifica tus datos." });
            }
            const string AdminEmail = "aldairreyess04@gmail.com";
            var textMessage = $"Usuario: {reportProfileView.Username}, Correo: {reportProfileView.Email}, Comentario: {reportProfileView.Reason}";
            var responseEmailSend = await _emailSender.SendEmailAsync(AdminEmail, "Denuncia | Manos Comprometidas", textMessage);
            if (!responseEmailSend.result)
            {
                return Json(new { success = false, message = "Error al enviar la denuncia." });
            }
            return Json(new { success = true, message = "El reporte se envió correctamente." });
        }
    }
}
