using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CardiacPatientMonitoringSystem.Models;

namespace CardiacPatientMonitoringSystem.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; }
    public DbSet<VitalSign> VitalSigns { get; set; }
    public DbSet<Medication> Medications { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<VitalSign>().HasOne(v => v.Patient).WithMany(p => p.VitalSigns)
              .HasForeignKey(v => v.PatientId).OnDelete(DeleteBehavior.Cascade);

      modelBuilder.Entity<Medication>().HasOne(m => m.Patient).WithMany(p => p.Medications)
              .HasForeignKey(m => m.PatientId).OnDelete(DeleteBehavior.Cascade); 

      modelBuilder.Entity<Patient>().HasData(
           new Patient
              {
                  Id = 1,
                  FullName = "Test Patient",
                  DateOfBirth = new DateTime(2000, 1, 1),
                  Gender = "Female",
                  PhoneNumber = "0596824700",
                  Email = "test@cardiac.com",
                  EmergencyContact = "0591128620"
              });  
             
    }
}