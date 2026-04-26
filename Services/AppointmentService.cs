using Microsoft.EntityFrameworkCore;
using VeterinarySystem.Core.Entities;
using VeterinarySystem.Core.Enums;
using VeterinarySystem.Infrastructure.Data;

namespace VeterinarySystem.Application.Services
{
    public class AppointmentService
    {
        private readonly VeterinaryDbContext _context;
        private readonly EmailService _emailService;

        public AppointmentService(VeterinaryDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<(bool Success, string Error)> CreateAsync(Appointment appointment)
        {
            try
            {
                // Validate future date
                if (appointment.Date.Date < DateTime.Today)
                    return (false, "Appointment date cannot be in the past.");

                // Validate time range
                if (appointment.EndTime <= appointment.StartTime)
                    return (false, "End time must be after start time.");

                // Check owner block
                var owner = await _context.Owners.FindAsync(appointment.OwnerId);
                if (owner == null) return (false, "Owner not found.");
                if (owner.IsBlocked && owner.BlockedUntil.HasValue && owner.BlockedUntil > DateTime.Now)
                    return (false, $"Owner is blocked from scheduling until {owner.BlockedUntil:dd/MM/yyyy}.");

                // Max 2 active appointments per pet
                var activeCount = await _context.Appointments
                    .CountAsync(a => a.PetId == appointment.PetId
                        && a.Status == AppointmentStatus.Scheduled);
                if (activeCount >= 2)
                    return (false, "Pet already has 2 active appointments scheduled.");

                // Check veterinarian overlap
                var vetConflict = await _context.Appointments
                    .AnyAsync(a => a.VeterinarianId == appointment.VeterinarianId
                        && a.Date == appointment.Date
                        && a.Status == AppointmentStatus.Scheduled
                        && a.StartTime < appointment.EndTime
                        && appointment.StartTime < a.EndTime);
                if (vetConflict)
                    return (false, "Veterinarian already has an appointment at that time.");

                // Check pet overlap
                var petConflict = await _context.Appointments
                    .AnyAsync(a => a.PetId == appointment.PetId
                        && a.Date == appointment.Date
                        && a.Status == AppointmentStatus.Scheduled
                        && a.StartTime < appointment.EndTime
                        && appointment.StartTime < a.EndTime);
                if (petConflict)
                    return (false, "Pet already has an appointment at that time.");

                // Check vet availability
                var vet = await _context.Veterinarians.FindAsync(appointment.VeterinarianId);
                if (vet == null) return (false, "Veterinarian not found.");
                if (appointment.StartTime < vet.WorkStart || appointment.EndTime > vet.WorkEnd)
                    return (false, "Appointment is outside veterinarian's working hours.");

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                // Send email notification
                await _emailService.SendAppointmentCreatedAsync(appointment);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Unexpected error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Error)> CancelAsync(int appointmentId)
        {
            try
            {
                var appointment = await _context.Appointments
                    .Include(a => a.Owner)
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null) return (false, "Appointment not found.");
                if (appointment.Status != AppointmentStatus.Scheduled)
                    return (false, "Only scheduled appointments can be cancelled.");

                appointment.Status = AppointmentStatus.Cancelled;
                await _context.SaveChangesAsync();

                await _emailService.SendAppointmentCancelledAsync(appointment);

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Unexpected error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Error)> MarkNoShowAsync(int appointmentId)
        {
            try
            {
                var appointment = await _context.Appointments
                    .Include(a => a.Owner)
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null) return (false, "Appointment not found.");

                appointment.Status = AppointmentStatus.NoShow;
                await _context.SaveChangesAsync();

                // Check no-show count (last 90 days)
                var noShowCount = await _context.Appointments
                    .CountAsync(a => a.OwnerId == appointment.OwnerId
                        && a.Status == AppointmentStatus.NoShow
                        && a.Date >= DateTime.Today.AddDays(-90));

                if (noShowCount >= 3)
                {
                    appointment.Owner.IsBlocked = true;
                    appointment.Owner.BlockedUntil = DateTime.Now.AddDays(7);
                    await _context.SaveChangesAsync();
                }

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Unexpected error: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Error)> MarkAttendedAsync(int appointmentId)
        {
            try
            {
                var appointment = await _context.Appointments.FindAsync(appointmentId);
                if (appointment == null) return (false, "Appointment not found.");

                appointment.Status = AppointmentStatus.Attended;
                await _context.SaveChangesAsync();

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Unexpected error: {ex.Message}");
            }
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Owner)
                .Include(a => a.Veterinarian)
                .OrderByDescending(a => a.Date).ThenBy(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetByPetAsync(int petId)
        {
            return await _context.Appointments
                .Include(a => a.Veterinarian)
                .Include(a => a.Treatment).ThenInclude(t => t!.TreatmentMedications).ThenInclude(tm => tm.Medication)
                .Where(a => a.PetId == petId)
                .OrderByDescending(a => a.Date)
                .ToListAsync();
        }
    }
}
