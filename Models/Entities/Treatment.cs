using System.ComponentModel.DataAnnotations;

namespace VeterinarySystem.Core.Entities
{
    public class Treatment
    {
        public int Id { get; set; }

        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!;

        [Required, MaxLength(500)]
        public string Diagnosis { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Observations { get; set; }

        public ICollection<TreatmentMedication> TreatmentMedications { get; set; } = new List<TreatmentMedication>();
    }

    public class Medication
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public int Stock { get; set; }

        public ICollection<TreatmentMedication> TreatmentMedications { get; set; } = new List<TreatmentMedication>();
    }

    public class TreatmentMedication
    {
        public int Id { get; set; }

        public int TreatmentId { get; set; }
        public Treatment Treatment { get; set; } = null!;

        public int MedicationId { get; set; }
        public Medication Medication { get; set; } = null!;

        [Required, MaxLength(100)]
        public string Dose { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Frequency { get; set; } = string.Empty;
    }
}
