using Microsoft.AspNetCore.Mvc;
using VeterinarySystem.Application.Services;

namespace VeterinarySystem.Web.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService) => _reportService = reportService;

        public async Task<IActionResult> Index()
        {
            var vets = await _reportService.VeterinariansWithMostAppointmentsAsync();
            var pets = await _reportService.MostAttendedPetsAsync();
            var meds = await _reportService.MostUsedMedicationsAsync();
            var noShow = await _reportService.NoShowRateAsync();

            ViewBag.TopVeterinarians = vets;
            ViewBag.TopPets = pets;
            ViewBag.TopMedications = meds;
            ViewBag.NoShowRate = noShow;

            return View();
        }
    }
}
