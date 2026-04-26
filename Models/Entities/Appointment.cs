using System.ComponentModel.DataAnnotations;
using VeterinarySystem.Core.Enums;

namespace VeterinarySystem.Core.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        public int PetId { get; set; }
        public Pet Pet { get; set; } = null!;

        public int OwnerId { get; set; }
        public Owner Owner { get; set; } = null!;

        public int VeterinarianId { get; set; }
        public Veterinarian Veterinarian { get; set; } = null!;

        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

        [MaxLength(500)]
        public string? Notes { get; set; }

        public Treatment? Treatment { get; set; }
    }
}
