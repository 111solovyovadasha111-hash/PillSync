using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PillSync.Api.Models;

namespace PillSync.Api.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // ���� ����������� DbSet ��� ������������� �������:
    // Medication, MedicalAnalysis, LabMeasurement.
    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<Analysis> Analyses => Set<Analysis>();
    public DbSet<LabMeasurement> LabMeasurements => Set<LabMeasurement>();
    public DbSet<DoseEvent> DoseEvents => Set<DoseEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        //����������� ������� Identity.
        base.OnModelCreating(builder);

        // ������ ��������� ����������� ������ ������������.
        builder.Entity<Medication>(entity =>
        {
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Добавляем дефолтное значение для времени приема
            entity.Property(m => m.IntakeTimes)
                .HasDefaultValue(new List<TimeOnly>());
        });
        
        // Настройка событий приёма
        builder.Entity<DoseEvent>(entity =>
        {
            // У одного пользователя много событий
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Если удаляем препарат, его события тоже удаляются
            entity.HasOne(x => x.Medication)
                .WithMany()
                .HasForeignKey(x => x.MedicationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Индекс для быстрого поиска событий за день (для календаря)
            entity.HasIndex(x => new { x.UserId, x.ScheduledAt });
        });

        // ������ ������� ����������� ������ ������������.
        builder.Entity<Analysis>()
            .HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // � ������ ������� ����� ���� ����� ���������.
        builder.Entity<LabMeasurement>()
            .HasOne<Analysis>()
            .WithMany()
            .HasForeignKey(x => x.AnalysisId)
            .OnDelete(DeleteBehavior.Cascade);

        // ��������� �������� ������� ����
        builder.Entity<RegistrationCode>(entity =>
        {
            entity.Property(x => x.NormalizedEmail)
                .HasMaxLength(256)
                .IsRequired();

            entity.Property(x => x.CodeHash)
                .HasMaxLength(512)
                .IsRequired();

            entity.HasIndex(x => x.NormalizedEmail)
                .IsUnique();
        });
    }

    public DbSet<RegistrationCode> RegistrationCodeChallenges
    => Set<RegistrationCode>();


}