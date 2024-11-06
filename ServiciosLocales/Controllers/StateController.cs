using DB.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interface;
using Services.ViewModels;

namespace ServiciosLocales.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StateController : Controller
    {
        private readonly IState _state;

        public StateController(IState state) {
            _state = state;
        }

        public async Task<IActionResult> Index()
        {
            var response = await _state.GetAllState();
            return View(response);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(StateViewModel stateView) {
            if (ModelState.IsValid)
            {
                var response = await _state.AddState(stateView);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("Create", stateView);
                }
                TempData["SuccessGlobal"] = "Se agrego el estado correctamente.";
                return RedirectToAction("Index", "State");
            }
            ModelState.AddModelError("", "Completa los campos.");
            return View();
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var stateResponse = await _state.DetailState(id);
            return View(stateResponse);
        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var stateResponse = await _state.DetailState(id);
            return View(stateResponse);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _state.DeleteState(id);
            if (!response.result)
            {
                TempData["ErrorGlobal"] = response.message;
                var states = await _state.GetAllState();
                return View("Index", states);
            }
            TempData["SuccessGlobal"] = "Se eliminó el estado correctamente.";
            return RedirectToAction("Index", "State");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(StateViewModel stateView)
        {
            if (ModelState.IsValid)
            {
                var response = await _state.UpdateState(stateView);
                if (!response.result)
                {
                    ModelState.AddModelError("", response.message);
                    return View("Edit", stateView);
                }
                TempData["SuccessGlobal"] = "Se actualizó el estado correctamente.";
                return RedirectToAction("Index", "State");
            }
            ModelState.AddModelError("", "Completa los campos.");
            return View();
        }
    }
}
