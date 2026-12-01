
using Microsoft.EntityFrameworkCore;
using MediConnect.Models;

namespace MediConnect.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Doctor> Doctors { get; set; }

        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<Hospital> Hospitals { get; set; }

        public DbSet<BloodStock> BloodStocks { get; set; }

        public DbSet<EmergencyResource> EmergencyResources { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<BloodStock>()
                .HasIndex(b => new { b.HospitalId, b.BloodGroup })
                .IsUnique();

            modelBuilder.Entity<Hospital>()
                .HasMany(h => h.BloodStocks)
                .WithOne(b => b.Hospital)
                .HasForeignKey(b => b.HospitalId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Hospital>()
                .HasOne(h => h.EmergencyResource)
                .WithOne(e => e.Hospital)
                .HasForeignKey<EmergencyResource>(e => e.HospitalId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Doctor>()
                .Property(d => d.ConsultationFee)
                .HasPrecision(18, 2);
        }
    }
}
