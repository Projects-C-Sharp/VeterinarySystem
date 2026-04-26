using Microsoft.EntityFrameworkCore;
using VeterinarySystem.Core.Entities;
using VeterinarySystem.Core.Enums;
using VeterinarySystem.Infrastructure.Data;

namespace VeterinarySystem.Application.Services
{
    public class TreatmentService
    {
        private readonly VeterinaryDbContext _context;
        private readonly EmailService _emailService;

        public TreatmentService(VeterinaryDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<(bool Success, string Error)> CreateAsync(Treatment treatment, List<TreatmentMedication> medications)
        {
            try
            {
                var appointment = await _context.Appointments
                    .Include(a => a.Pet)
                    .FirstOrDefaultAsync(a => a.Id == treatment.AppointmentId);

                if (appointment == null) return (false, "Appointment not found.");
                if (appointment.Status != AppointmentStatus.Attended)
                    return (false, "Treatments can only be added to attended appointments.");

                var existing = await _context.Treatments
                    .AnyAsync(t => t.AppointmentId == treatment.AppointmentId);
                if (existing) return (false, "This appointment already has a treatment registered.");

                // Validate medication stock (simulated)
                foreach (var med in medications)
                {
                    var medication = await _context.Medications.FindAsync(med.MedicationId);
                    if (medication == null) return (false, $"Medication ID {med.MedicationId} not found.");
                    if (medication.Stock <= 0) return (false, $"Medication '{medication.Name}' is out of stock.");
                    medication.Stock--;
                }

                treatment.TreatmentMedications = medications;
                _context.Treatments.Add(treatment);
                await _context.SaveChangesAsync();

                await _emailService.SendTreatmentAssignedAsync(appointment, treatment);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Unexpected error: {ex.Message}");
            }
        }

        public async Task<Treatment?> GetByAppointmentAsync(int appointmentId)
        {
            return await _context.Treatments
                .Include(t => t.TreatmentMedications).ThenInclude(tm => tm.Medication)
                .FirstOrDefaultAsync(t => t.AppointmentId == appointmentId);
        }
    }
}
