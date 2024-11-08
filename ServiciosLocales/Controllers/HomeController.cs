using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        public async Task<IActionResult> Index()
        {
            var responseListCategory = await _category.GetCategoriesByActive(true);
            var responseRandomProfiles = await _account.FilterProfilesRandom(16);


            var responseData = new HomeDataViewModel();
            responseData.ListCategory = responseListCategory;
            responseData.ListProfilesRandom = responseRandomProfiles;
            return View(responseData);
        }

        public IActionResult TermsConditions() { 
            return View();
        }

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