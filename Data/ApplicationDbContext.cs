using HealthRecordsManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HealthRecordsManagementSystem.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<HealthProfile> HealthProfiles => Set<HealthProfile>();

    public DbSet<MedicalDocument> MedicalDocuments => Set<MedicalDocument>();

    public DbSet<MedicalNote> MedicalNotes => Set<MedicalNote>();

    public DbSet<LabResult> LabResults => Set<LabResult>();

    public DbSet<WeightRecord> WeightRecords => Set<WeightRecord>();

    public DbSet<FoodRecommendation> FoodRecommendations => Set<FoodRecommendation>();

    public DbSet<HealthyHabit> HealthyHabits => Set<HealthyHabit>();

    public DbSet<HabitLog> HabitLogs => Set<HabitLog>();

    public DbSet<Appointment> Appointments => Set<Appointment>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<HealthProfile>()
            .HasIndex(x => x.UserId)
            .IsUnique();

        builder.Entity<LabResult>()
            .HasIndex(x => new { x.UserId, x.TestName, x.TestDate });

        builder.Entity<WeightRecord>()
            .HasIndex(x => new { x.UserId, x.RecordedAt });

        builder.Entity<MedicalDocument>()
            .HasIndex(x => new { x.UserId, x.DocumentDate });

        builder.Entity<HabitLog>()
            .HasIndex(x => new { x.UserId, x.HealthyHabitId, x.LogDate })
            .IsUnique();
    }
}