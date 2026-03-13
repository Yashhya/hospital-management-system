using Microsoft.EntityFrameworkCore;
using HospitalManagement.API.Models;

namespace HospitalManagement.API.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Specialization> Specializations { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Bill> Bills { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
            });

            // Specialization
            modelBuilder.Entity<Specialization>(entity =>
            {
                entity.HasIndex(s => s.SpecializationName).IsUnique();
            });

            // Doctor -> Specialization
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasOne(d => d.Specialization)
                      .WithMany(s => s.Doctors)
                      .HasForeignKey(d => d.SpecializationId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // DoctorSchedule -> Doctor
            modelBuilder.Entity<DoctorSchedule>(entity =>
            {
                entity.HasOne(ds => ds.Doctor)
                      .WithMany(d => d.Schedules)
                      .HasForeignKey(ds => ds.DoctorId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Appointment -> Patient, Doctor
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasOne(a => a.Patient)
                      .WithMany(p => p.Appointments)
                      .HasForeignKey(a => a.PatientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Doctor)
                      .WithMany(d => d.Appointments)
                      .HasForeignKey(a => a.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // MedicalRecord -> Appointment (one-to-one)
            modelBuilder.Entity<MedicalRecord>(entity =>
            {
                entity.HasOne(mr => mr.Appointment)
                      .WithOne(a => a.MedicalRecord)
                      .HasForeignKey<MedicalRecord>(mr => mr.AppointmentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Bill -> Appointment (one-to-one)
            modelBuilder.Entity<Bill>(entity =>
            {
                entity.HasOne(b => b.Appointment)
                      .WithOne(a => a.Bill)
                      .HasForeignKey<Bill>(b => b.AppointmentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
