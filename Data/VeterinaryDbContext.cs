using Microsoft.EntityFrameworkCore;
using VeterinarySystem.Core.Entities;

namespace VeterinarySystem.Infrastructure.Data
{
    public class VeterinaryDbContext : DbContext
    {
        public VeterinaryDbContext(DbContextOptions<VeterinaryDbContext> options) : base(options) { }

        public DbSet<Owner> Owners => Set<Owner>();
        public DbSet<Pet> Pets => Set<Pet>();
        public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Treatment> Treatments => Set<Treatment>();
        public DbSet<Medication> Medications => Set<Medication>();
        public DbSet<TreatmentMedication> TreatmentMedications => Set<TreatmentMedication>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Owner
            modelBuilder.Entity<Owner>(e =>
            {
                e.HasIndex(o => o.Document).IsUnique();
                e.HasIndex(o => o.Email).IsUnique();
                e.Property(o => o.Name).IsRequired().HasMaxLength(150);
                e.Property(o => o.Document).IsRequired().HasMaxLength(20);
                e.Property(o => o.Phone).IsRequired().HasMaxLength(20);
                e.Property(o => o.Email).IsRequired().HasMaxLength(150);
            });

            // Pet
            modelBuilder.Entity<Pet>(e =>
            {
                e.Property(p => p.Weight).HasColumnType("decimal(6,2)");
                e.HasOne(p => p.Owner)
                    .WithMany(o => o.Pets)
                    .HasForeignKey(p => p.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Veterinarian unique constraint
            modelBuilder.Entity<Veterinarian>(e =>
            {
                e.HasIndex(v => new { v.Name, v.Specialty }).IsUnique();
            });

            // Appointment
            modelBuilder.Entity<Appointment>(e =>
            {
                e.HasOne(a => a.Pet)
                    .WithMany(p => p.Appointments)
                    .HasForeignKey(a => a.PetId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.Owner)
                    .WithMany()
                    .HasForeignKey(a => a.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.Veterinarian)
                    .WithMany(v => v.Appointments)
                    .HasForeignKey(a => a.VeterinarianId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Treatment - one-to-one with Appointment
            modelBuilder.Entity<Treatment>(e =>
            {
                e.HasOne(t => t.Appointment)
                    .WithOne(a => a.Treatment)
                    .HasForeignKey<Treatment>(t => t.AppointmentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // TreatmentMedication
            modelBuilder.Entity<TreatmentMedication>(e =>
            {
                e.HasOne(tm => tm.Treatment)
                    .WithMany(t => t.TreatmentMedications)
                    .HasForeignKey(tm => tm.TreatmentId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(tm => tm.Medication)
                    .WithMany(m => m.TreatmentMedications)
                    .HasForeignKey(tm => tm.MedicationId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed medications
            modelBuilder.Entity<Medication>().HasData(
                new Medication { Id = 1, Name = "Amoxicillin 250mg", Stock = 100 },
                new Medication { Id = 2, Name = "Ivermectin 1%", Stock = 50 },
                new Medication { Id = 3, Name = "Meloxicam 1.5mg/ml", Stock = 80 },
                new Medication { Id = 4, Name = "Metronidazole 250mg", Stock = 60 },
                new Medication { Id = 5, Name = "Dexamethasone 2mg/ml", Stock = 40 }
            );
        }
    }
}
