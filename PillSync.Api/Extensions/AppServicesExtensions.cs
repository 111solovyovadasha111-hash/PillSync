using FluentValidation;
using PillSync.Api.Handlers;
using PillSync.Api.Validators;
using PillSync.Api.Services;
using PillSync.Data.Repositories;
using PillSync.Data.Repositories.Cache;
using Microsoft.AspNetCore.Identity;
using PillSync.Models;

namespace PillSync.Api.Extensions;

/// <summary>
/// Расширения для регистрации бизнес-сервисов, репозиториев и инфраструктуры (почта).
/// </summary>
public static class AppServicesExtensions
{
    /// <summary>
    /// Регистрирует сервисы бизнес-логики, репозитории для работы с БД и SMTP-клиент.
    /// </summary>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <param name="config">Конфигурация приложения.</param>
    /// <returns>Коллекция сервисов для дальнейшей настройки.</returns>
    public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<IMedicationService, MedicationService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IMedicationIntakeService, MedicationIntakeService>();
        services.AddScoped<IOwnedMedicationLoader, OwnedMedicationLoader>();

        services.AddScoped<IMedicationRepository, MedicationRepository>();
        services.AddScoped<IAnalysisRepository, AnalysisRepository>();
        services.AddScoped<ILabMeasurementRepository, LabMeasurementRepository>();
        services.AddScoped<IDoseEventRepository, DoseEventRepository>();
        services.AddScoped<IRegistrationCodeRepository, RegistrationCodeRepository>();
        
        services.AddScoped<AuthHandler>();
        services.AddScoped<MedicationsHandler>();
        services.AddScoped<EventsHandler>();
        services.AddScoped<ProfileHandler>();

        services.Configure<SmtpOptions>(config.GetSection("Smtp"));
        services.AddTransient<IEmailSender, SmtpEmailSender>();

        services.AddScoped<IPasswordHasher<RegistrationCode>, PasswordHasher<RegistrationCode>>();

        services.AddValidatorsFromAssemblyContaining<MedicationCreateDtoValidator>();

        services.AddHealthChecks();
        
        return services;
    }
}
