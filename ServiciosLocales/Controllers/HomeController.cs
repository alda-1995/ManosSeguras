using DB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Services.Interface;
using Services.ViewModels;
using ServiciosLocales.Models;
using System.Diagnostics;

namespace ServiciosLocales.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategory _category;
        private readonly IAccount _account;
        private readonly IMunicipalitie _municipalitie;
        public HomeController(ICategory category, IAccount account, IMunicipalitie municipalitie)
        {
            _category = category;
            _account = account;
            _municipalitie = municipalitie;
        }

        public IActionResult SaveCookieMunicipalitie(string? municipalitie) {
            if (string.IsNullOrEmpty(municipalitie))
            {
                return RedirectToAction("Index");
            }

            var options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(7)
            };

            Response.Cookies.Delete("municipalitieSelected");
            Response.Cookies.Append("municipalitieSelected", municipalitie, options);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Index()
        {
            var municipalitieSelected = Request.Cookies.TryGetValue("municipalitieSelected", out var value) ? value : "";
            var responseListMunici = await _municipalitie.GetAllSMunicipalitiesByActive(true, "pue");
            var responseListCategory = await _category.GetCategoriesByActive(true);
            var responseRandomProfiles = await _account.FilterProfilesRandom(16, municipalitieSelected);

            var nameMunicipioSelected = responseListMunici.Where(m => m.Slug ==  municipalitieSelected).Select(m => m.Name).FirstOrDefault();
            var responseData = new HomeDataViewModel();
            responseData.ListCategory = responseListCategory;
            responseData.ListProfilesRandom = responseRandomProfiles;
            responseData.ListMunicipalitie = responseListMunici;
            ViewBag.MunicipalitieSelected = municipalitieSelected;
            ViewBag.MunicipalitieNameSelected = nameMunicipioSelected ?? "";
            return View(responseData);
        }

        [Route("terminos-condiciones")]
        public IActionResult TermsConditions() { 
            return View();
        }

        [Route("aviso-privacidad")]
        public IActionResult PrivacyPolicy() {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }

        public IActionResult Denied() {
            return View(); 
        }

        public IActionResult NotFound()
        {   
            return View();
        }
    }
}