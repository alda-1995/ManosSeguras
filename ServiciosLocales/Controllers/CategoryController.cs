using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Interface;
using Services.ViewModels;

namespace ServiciosLocales.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategory _category;
        private readonly IAccount _account;

        public CategoryController(ICategory category, IAccount account)
        {
            _category = category;
            _account = account;
        }

        public async Task<IActionResult> Index()
        {
            var response = await _category.GetAllCategories();
            return View(response);
        }

        public IActionResult Create() { 
           return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory(CategoryViewModel categoryView)
        {
            if (ModelState.IsValid)
            {
                var response = await  _category.AddCategory(categoryView);
                if (!response.result) {
                    ModelState.AddModelError("", response.message);
                    return View("Create", categoryView);
                }
                TempData["SuccessGlobal"] = "Se agrego la categoría correctamente.";
                return RedirectToAction("Index", "Category");
            }
            ModelState.AddModelError("", "Completa los campos.");
            return View("Create", categoryView);
        }

        public async Task<IActionResult> Edit(int? id) {
            if(id == null)
            {
                return NotFound();
            }
            var categoryResponse = await _category.DetailCategory(id);
            return View(categoryResponse);
        }

        public async Task<IActionResult> DetailCategory(int? id) {
            if (id == null)
            {
                return NotFound();
            }
            var categoryResponse = await _category.DetailCategory(id);
            return View(categoryResponse);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCategory(CategoryViewModel categoryView) {
            if (ModelState.IsValid)
            {
                var response = await _category.UpdateCategory(categoryView);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("Edit", categoryView);
                }
                TempData["SuccessGlobal"] = "Se actualizó la categoría correctamente.";
                return RedirectToAction("Index", "Category");
            }
            ModelState.AddModelError("", "Completa los campos.");
            return View();
        }

        public async Task<IActionResult> DeleteCategory(int id)
        {
            var response = await _category.DeleteCategory(id);
            if (!response.result)
            {
                TempData["ErrorGlobal"] = response.message;
                var categories = await _category.GetAllCategories();
                return View("Index", categories);
            }
            TempData["SuccessGlobal"] = "Se eliminó la categoría correctamente.";
            return RedirectToAction("Index", "Category");
        }

        [AllowAnonymous]
        public async Task<IActionResult> ListProfilesByCategory(FilterProfilesViewModel filterProfiles) {
            var listProfilesFilter = await _account.FilterProfilesPaginate(filterProfiles, 28);
            var responseListCategory = await _category.GetCategoriesByActive(true);
            ViewBag.CategorieSelected = filterProfiles.Category;
            ViewBag.Categories = new SelectList(responseListCategory, "Slug", "Name");
            ViewBag.CurrentPage = filterProfiles.CurrentPage;
            ViewBag.SearchName = filterProfiles.SearchName;
            return View(listProfilesFilter);
        }
    }
}