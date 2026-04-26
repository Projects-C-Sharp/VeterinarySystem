using System.ComponentModel.DataAnnotations;
using VeterinarySystem.Core.Enums;

namespace VeterinarySystem.Core.Entities
{
    public class Pet
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public Species Species { get; set; }

        [MaxLength(100)]
        public string Breed { get; set; } = string.Empty;

        public int AgeYears { get; set; }
        public decimal Weight { get; set; }

        public int OwnerId { get; set; }
        public Owner Owner { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
