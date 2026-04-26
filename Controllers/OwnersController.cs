using Microsoft.AspNetCore.Mvc;
using VeterinarySystem.Application.Services;
using VeterinarySystem.Core.Entities;

namespace VeterinarySystem.Web.Controllers
{
    public class OwnersController : Controller
    {
        private readonly OwnerService _ownerService;

        public OwnersController(OwnerService ownerService) => _ownerService = ownerService;

        public async Task<IActionResult> Index()
            => View(await _ownerService.GetAllAsync());

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Owner owner)
        {
            if (!ModelState.IsValid) return View(owner);
            var (success, error) = await _ownerService.CreateAsync(owner);
            if (!success) { ModelState.AddModelError("", error); return View(owner); }
            TempData["Success"] = "Owner registered successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var owner = await _ownerService.GetByIdAsync(id);
            if (owner == null) return NotFound();
            return View(owner);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Owner owner)
        {
            if (!ModelState.IsValid) return View(owner);
            var (success, error) = await _ownerService.UpdateAsync(owner);
            if (!success) { ModelState.AddModelError("", error); return View(owner); }
            TempData["Success"] = "Owner updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, error) = await _ownerService.DeleteAsync(id);
            TempData[success ? "Success" : "Error"] = success ? "Owner deleted." : error;
            return RedirectToAction(nameof(Index));
        }
    }
}
