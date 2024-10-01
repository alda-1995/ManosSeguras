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

        public AccountController(IAccount account, ICategory category, IAuth auth)
        {
            this._account = account;
            _category = category;
            _auth = auth;
        }

        public async Task<IActionResult> Profile()
        {
            var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var responseUserProfile = await _auth.GetUserById(idUser);
            if (responseUserProfile == null)
            {
                return View("NotFound");
            }

            var detailProfile = await _account.GetProfileByUserId(idUser);
            if (detailProfile != null)
            {
                responseUserProfile.ImageUrl = detailProfile.ImageUrl;
            }
            return View(responseUserProfile);
        }

        public async Task<IActionResult> CreateProfile()
        {
            var responseListCategory = await _category.GetAllCategories();

            ViewBag.Categories = new SelectList(responseListCategory, "Id", "Name");
            return View();
        }

        public async Task<IActionResult> SaveProfile(ProfileViewModel profileView)
        {
            if (ModelState.IsValid)
            {
                var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var response = await _account.AddProfileMember(profileView, idUser);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("CreateProfile", profileView);
                }
                TempData["SuccessGlobal"] = "Se creo tu perfil correctamente.";
                return RedirectToAction("UploadProfileImage", "Account");
            }
            ModelState.AddModelError("", "Completa los campos requeridos.");
            return View("CreateProfile", profileView);
        }

        public IActionResult UploadProfileImage()
        {
            return View();
        }

        public async Task<IActionResult> UpdateImageProfile(ProfileImageViewModel profileImage)
        {
            if (ModelState.IsValid)
            {
                var idUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var imgData = (profileImage.ImageFile != null) ? FileImageHelper.ConvertImageToByte(profileImage.ImageFile) : null;
                var response = await _account.UpdateImage(imgData, idUser);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("UploadProfileImage", profileImage);
                }
                TempData["SuccessGlobal"] = "Se actualizó tu imagen del perfil correctamente.";
                return RedirectToAction("Index", "Dashboard");
            }
            return View("UploadProfileImage", profileImage);
        }
    }
}
