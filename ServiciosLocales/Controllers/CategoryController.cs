using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using Services.ViewModels;

namespace ServiciosLocales.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategory _category;

        public CategoryController(ICategory category)
        {
            _category = category;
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
        public IActionResult ListProfilesByCategory() {
            //if (string.IsNullOrEmpty(filter))
            //{
            //    return NotFound();
            //}
            return View();
        }
    }
}