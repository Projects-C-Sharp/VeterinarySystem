using Microsoft.EntityFrameworkCore;
using VeterinarySystem.Core.Entities;
using VeterinarySystem.Infrastructure.Data;

namespace VeterinarySystem.Application.Services
{
    public class VeterinarianService
    {
        private readonly VeterinaryDbContext _context;

        public VeterinarianService(VeterinaryDbContext context) => _context = context;

        public async Task<List<Veterinarian>> GetAllAsync() =>
            await _context.Veterinarians.OrderBy(v => v.Name).ToListAsync();

        public async Task<Veterinarian?> GetByIdAsync(int id) =>
            await _context.Veterinarians.FindAsync(id);

        public async Task<(bool Success, string Error)> CreateAsync(Veterinarian vet)
        {
            try
            {
                var dup = await _context.Veterinarians
                    .AnyAsync(v => v.Name == vet.Name && v.Specialty == vet.Specialty);
                if (dup) return (false, "A veterinarian with the same name and specialty already exists.");

                if (vet.WorkEnd <= vet.WorkStart)
                    return (false, "Work end time must be after work start time.");

                _context.Veterinarians.Add(vet);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error creating veterinarian: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Error)> UpdateAsync(Veterinarian vet)
        {
            try
            {
                var dup = await _context.Veterinarians
                    .AnyAsync(v => v.Name == vet.Name && v.Specialty == vet.Specialty && v.Id != vet.Id);
                if (dup) return (false, "A veterinarian with the same name and specialty already exists.");

                _context.Veterinarians.Update(vet);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error updating veterinarian: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Error)> DeleteAsync(int id)
        {
            try
            {
                var vet = await _context.Veterinarians
                    .Include(v => v.Appointments)
                    .FirstOrDefaultAsync(v => v.Id == id);
                if (vet == null) return (false, "Veterinarian not found.");
                if (vet.Appointments.Any()) return (false, "Cannot delete veterinarian with appointment history.");

                _context.Veterinarians.Remove(vet);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error deleting veterinarian: {ex.Message}");
            }
        }
    }
}
