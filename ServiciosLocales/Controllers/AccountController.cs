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
        private readonly ICategory _category;

        public AccountController(IAccount account, ICategory category)
        {
            this._account = account;
            _category = category;
        }

        public IActionResult Profile()
        {
            return View();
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
                var imgData = FileImageHelper.ConvertImageToByte(profileImage.ImageFile);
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
