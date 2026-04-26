using Microsoft.EntityFrameworkCore;
using VeterinarySystem.Core.Entities;
using VeterinarySystem.Infrastructure.Data;

namespace VeterinarySystem.Application.Services
{
    public class OwnerService
    {
        private readonly VeterinaryDbContext _context;

        public OwnerService(VeterinaryDbContext context) => _context = context;

        public async Task<List<Owner>> GetAllAsync() =>
            await _context.Owners.Include(o => o.Pets).OrderBy(o => o.Name).ToListAsync();

        public async Task<Owner?> GetByIdAsync(int id) =>
            await _context.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.Id == id);

        public async Task<(bool Success, string Error)> CreateAsync(Owner owner)
        {
            try
            {
                var dupDoc = await _context.Owners.AnyAsync(o => o.Document == owner.Document);
                if (dupDoc) return (false, "An owner with that document already exists.");

                var dupEmail = await _context.Owners.AnyAsync(o => o.Email == owner.Email);
                if (dupEmail) return (false, "An owner with that email already exists.");

                _context.Owners.Add(owner);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error creating owner: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Error)> UpdateAsync(Owner owner)
        {
            try
            {
                var dupDoc = await _context.Owners
                    .AnyAsync(o => o.Document == owner.Document && o.Id != owner.Id);
                if (dupDoc) return (false, "An owner with that document already exists.");

                var dupEmail = await _context.Owners
                    .AnyAsync(o => o.Email == owner.Email && o.Id != owner.Id);
                if (dupEmail) return (false, "An owner with that email already exists.");

                _context.Owners.Update(owner);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error updating owner: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Error)> DeleteAsync(int id)
        {
            try
            {
                var owner = await _context.Owners.Include(o => o.Pets).FirstOrDefaultAsync(o => o.Id == id);
                if (owner == null) return (false, "Owner not found.");
                if (owner.Pets.Any()) return (false, "Cannot delete owner with registered pets.");

                _context.Owners.Remove(owner);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error deleting owner: {ex.Message}");
            }
        }
    }

    public class PetService
    {
        private readonly VeterinaryDbContext _context;

        public PetService(VeterinaryDbContext context) => _context = context;

        public async Task<List<Pet>> GetAllAsync() =>
            await _context.Pets.Include(p => p.Owner).OrderBy(p => p.Name).ToListAsync();

        public async Task<Pet?> GetByIdAsync(int id) =>
            await _context.Pets.Include(p => p.Owner).FirstOrDefaultAsync(p => p.Id == id);

        public async Task<(bool Success, string Error)> CreateAsync(Pet pet)
        {
            try
            {
                _context.Pets.Add(pet);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error creating pet: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Error)> UpdateAsync(Pet pet)
        {
            try
            {
                _context.Pets.Update(pet);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error updating pet: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Error)> DeleteAsync(int id)
        {
            try
            {
                var pet = await _context.Pets.Include(p => p.Appointments).FirstOrDefaultAsync(p => p.Id == id);
                if (pet == null) return (false, "Pet not found.");
                if (pet.Appointments.Any()) return (false, "Cannot delete pet with appointment history.");

                _context.Pets.Remove(pet);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Error deleting pet: {ex.Message}");
            }
        }
    }
}
