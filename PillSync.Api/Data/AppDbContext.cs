using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PillSync.Api.Models;
using System.Reflection.Emit;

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

    public DbSet<PairInteractionCache> PairInteractionCaches => Set<PairInteractionCache>();

    public DbSet<MealRuleCache> MealRuleCaches => Set<MealRuleCache>();

    public DbSet<ProductInteractionCache> ProductInteractionCaches => Set<ProductInteractionCache>();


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

            // Ограничения длины (защита от длинных строк)
            entity.Property(m => m.Name).HasMaxLength(200).IsRequired();
            entity.Property(m => m.ActiveIngredient).HasMaxLength(200);
            entity.Property(m => m.Dose).HasMaxLength(50).IsRequired();
            entity.Property(m => m.DoseUnit).HasMaxLength(20).IsRequired();

            // Добавляем дефолтное значение для времени приема
            entity.Property(m => m.IntakeTimes)
                .HasColumnType("time without time zone[]")
                .HasDefaultValueSql("'{}'::time without time zone[]");
        });


        // Настройка событий приёма
        builder.Entity<DoseEvent>(entity =>
        {
            // У одного пользователя много событий
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ограничение длины для UserId (450 — стандарт Identity)
            entity.Property(e => e.UserId)
                .HasMaxLength(450)
                .IsRequired();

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

        builder.Entity<PairInteractionCache>(entity =>
        {
            entity.ToTable("pair_interaction_cache", table =>
            {
                table.HasCheckConstraint(
                    "ck_pair_interaction_cache_verdict",
                    "\"verdict\" IN ('Contraindicated', 'Caution', 'NotFound')");
            });

            entity.HasKey(x => x.PairKey);

            entity.Property(x => x.PairKey)
                .HasColumnName("pair_key")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(x => x.Verdict)
                .HasColumnName("verdict")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(x => x.Summary)
                .HasColumnName("summary")
                .HasColumnType("text");

            entity.Property(x => x.SourceUrl)
                .HasColumnName("source_url")
                .HasColumnType("text");

            entity.Property(x => x.ParserVersion)
                .HasColumnName("parser_version")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(x => x.CheckedAt)
                .HasColumnName("checked_at")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.Property(x => x.ExpiresAt)
                .HasColumnName("expires_at")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.HasIndex(x => x.ExpiresAt)
                .HasDatabaseName("ix_pair_interaction_cache_expires_at");
        });

        builder.Entity<AppUser>(entity =>
        {
            entity.Property(x => x.ChronicDiseases)
                .HasColumnType("text[]")
                .HasDefaultValueSql("'{}'::text[]");

            entity.Property(x => x.RemindersEnabled)
                .HasDefaultValue(true);
        });

        builder.Entity<MealRuleCache>(entity =>
        {
            entity.ToTable("meal_rule_cache", table =>
            {
                table.HasCheckConstraint(
                    "ck_meal_rule_cache_relation",
                    "\"relation\" IN ('WithMeal', 'BeforeMeal', 'AfterMeal', " +
                    "'Fasting', 'Independent', 'BeforeOrAfterMeal', 'Unknown')");

                table.HasCheckConstraint(
                    "ck_meal_rule_cache_offset_minutes",
                    "\"offset_minutes\" BETWEEN 0 AND 240");
            });

            entity.HasKey(x => new { x.ActiveIngredient, x.ReleaseForm });

            entity.Property(x => x.ReleaseForm)
                .HasColumnName("release_form")
                .HasColumnType("text")
                .HasDefaultValue("Unknown")
                .IsRequired();

            entity.Property(x => x.ActiveIngredient)
                .HasColumnName("active_ingredient")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(x => x.Relation)
                .HasColumnName("relation")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(x => x.OffsetMinutes)
                .HasColumnName("offset_minutes")
                .HasDefaultValue(0)
                .IsRequired();

            entity.Property(x => x.SourceUrl)
                .HasColumnName("source_url")
                .HasColumnType("text");

            entity.Property(x => x.ParserVersion)
                .HasColumnName("parser_version")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(x => x.CheckedAt)
                .HasColumnName("checked_at")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.Property(x => x.ExpiresAt)
                .HasColumnName("expires_at")
                .HasColumnType("timestamp with time zone")
                .IsRequired();
        });

        builder.Entity<ProductInteractionCache>(e =>
        {
            e.ToTable("product_interaction_cache", table =>
            {
                table.HasCheckConstraint(
                    "ck_product_interaction_cache_verdict",
                    "\"verdict\" IN ('Forbidden', 'Limited', 'Allowed')");
            });

            e.HasKey(x => x.ProductKey);

            e.Property(x => x.ProductKey)
                .HasColumnName("product_key")
                .HasColumnType("text")
                .IsRequired();

            e.Property(x => x.Verdict)
                .HasColumnName("verdict")
                .HasColumnType("text")
                .IsRequired();

            e.Property(x => x.Evidence)
                .HasColumnName("evidence")
                .HasColumnType("text");

            e.Property(x => x.SourceUrl)
                .HasColumnName("source_url")
                .HasColumnType("text");

            e.Property(x => x.ParserVersion)
                .HasColumnName("parser_version")
                .HasColumnType("text")
                .IsRequired();

            e.Property(x => x.CheckedAt)
                .HasColumnName("checked_at")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            e.Property(x => x.ExpiresAt)
                .HasColumnName("expires_at")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            e.HasIndex(x => x.ExpiresAt)
                .HasDatabaseName("ix_product_interaction_cache_expires_at");
        });
    }

    public DbSet<RegistrationCode> RegistrationCodeChallenges
    => Set<RegistrationCode>();
}