using System.ComponentModel.DataAnnotations;

namespace VeterinarySystem.Core.Entities
{
    public class Veterinarian
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Specialty { get; set; } = string.Empty;

        public TimeSpan WorkStart { get; set; }
        public TimeSpan WorkEnd { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
