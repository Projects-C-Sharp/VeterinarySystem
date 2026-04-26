using Microsoft.EntityFrameworkCore;
using VeterinarySystem.Core.Enums;
using VeterinarySystem.Infrastructure.Data;

namespace VeterinarySystem.Application.Services
{
    public class ReportDto
    {
        public string Label { get; set; } = string.Empty;
        public int Count { get; set; }
        public double? Rate { get; set; }
    }

    public class ReportService
    {
        private readonly VeterinaryDbContext _context;

        public ReportService(VeterinaryDbContext context)
        {
            _context = context;
        }

        public async Task<List<ReportDto>> VeterinariansWithMostAppointmentsAsync()
        {
            return await _context.Appointments
                .GroupBy(a => a.Veterinarian.Name)
                .Select(g => new ReportDto
                {
                    Label = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(r => r.Count)
                .Take(10)
                .ToListAsync();
        }

        public async Task<List<ReportDto>> MostAttendedPetsAsync()
        {
            return await _context.Appointments
                .Where(a => a.Status == AppointmentStatus.Attended)
                .GroupBy(a => a.Pet.Name)
                .Select(g => new ReportDto
                {
                    Label = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(r => r.Count)
                .Take(10)
                .ToListAsync();
        }

        public async Task<List<ReportDto>> MostUsedMedicationsAsync()
        {
            return await _context.TreatmentMedications
                .GroupBy(tm => tm.Medication.Name)
                .Select(g => new ReportDto
                {
                    Label = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(r => r.Count)
                .Take(10)
                .ToListAsync();
        }

        public async Task<ReportDto> NoShowRateAsync()
        {
            var total = await _context.Appointments.CountAsync();
            var noShows = await _context.Appointments
                .CountAsync(a => a.Status == AppointmentStatus.NoShow);

            double rate = total > 0 ? Math.Round((double)noShows / total * 100, 2) : 0;

            return new ReportDto
            {
                Label = "No-Show Rate",
                Count = noShows,
                Rate = rate
            };
        }
    }
}
