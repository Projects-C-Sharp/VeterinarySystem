using System.ComponentModel.DataAnnotations;

namespace VeterinarySystem.Core.Entities
{
    public class Owner
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Document { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        public bool IsBlocked { get; set; } = false;
        public DateTime? BlockedUntil { get; set; }

        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
