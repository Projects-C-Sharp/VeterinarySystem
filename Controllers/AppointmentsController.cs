using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VeterinarySystem.Application.Services;
using VeterinarySystem.Core.Entities;
using VeterinarySystem.Core.Enums;

namespace VeterinarySystem.Web.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly AppointmentService _appointmentService;
        private readonly PetService _petService;
        private readonly OwnerService _ownerService;
        private readonly VeterinarianService _veterinarianService;

        public AppointmentsController(
            AppointmentService appointmentService,
            PetService petService,
            OwnerService ownerService,
            VeterinarianService veterinarianService)
        {
            _appointmentService = appointmentService;
            _petService = petService;
            _ownerService = ownerService;
            _veterinarianService = veterinarianService;
        }

        public async Task<IActionResult> Index()
        {
            var appointments = await _appointmentService.GetAllAsync();
            return View(appointments);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(appointment);
            }

            var (success, error) = await _appointmentService.CreateAsync(appointment);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error);
                await PopulateDropdownsAsync();
                return View(appointment);
            }

            TempData["Success"] = "Appointment scheduled successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var (success, error) = await _appointmentService.CancelAsync(id);
            TempData[success ? "Success" : "Error"] = success ? "Appointment cancelled." : error;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAttended(int id)
        {
            var (success, error) = await _appointmentService.MarkAttendedAsync(id);
            TempData[success ? "Success" : "Error"] = success ? "Appointment marked as attended." : error;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkNoShow(int id)
        {
            var (success, error) = await _appointmentService.MarkNoShowAsync(id);
            TempData[success ? "Success" : "Error"] = success ? "Appointment marked as no-show." : error;
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync()
        {
            var pets = await _petService.GetAllAsync();
            var owners = await _ownerService.GetAllAsync();
            var vets = await _veterinarianService.GetAllAsync();

            ViewBag.Pets = new SelectList(pets, "Id", "Name");
            ViewBag.Owners = new SelectList(owners, "Id", "Name");
            ViewBag.Veterinarians = new SelectList(vets, "Id", "Name");
        }
    }
}
