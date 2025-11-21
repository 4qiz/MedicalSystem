using MedicalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Disease> Diseases => Set<Disease>();
        public DbSet<PatientDisease> PatientDiseases => Set<PatientDisease>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.Property(p => p.FullName).IsRequired().HasMaxLength(200);
                entity.Property(p => p.BirthDate).HasColumnType("timestamp without time zone");
            });

            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasIndex(d => d.Specialty).IsUnique();
                entity.Property(d => d.FullName).IsRequired().HasMaxLength(200);
                entity.Property(d => d.Specialty).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Disease>(entity =>
            {
                entity.Property(d => d.Name).IsRequired().HasMaxLength(200);
                entity.Property(d => d.Description).HasMaxLength(500);
            });

            modelBuilder.Entity<PatientDisease>().HasKey(pd => new { pd.PatientId, pd.DiseaseId });

            modelBuilder.Entity<PatientDisease>()
                .HasOne(pd => pd.Patient)
                .WithMany(p => p.PatientDiseases)
                .HasForeignKey(pd => pd.PatientId);

            modelBuilder.Entity<PatientDisease>()
                .HasOne(pd => pd.Disease)
                .WithMany(d => d.PatientDiseases)
                .HasForeignKey(pd => pd.DiseaseId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
