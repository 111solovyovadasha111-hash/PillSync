using PillSync.Api.Data;
using PillSync.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace PillSync.Api.Services;

public class ScheduleService : IScheduleService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ScheduleService> _logger;
    private static readonly TimeSpan EkbOffset = TimeSpan.FromHours(5);

    public ScheduleService(AppDbContext context, ILogger<ScheduleService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Метод генерации событий для препарата
    public async Task GenerateEventsForMedicationAsync(Medication medication, int daysAhead = 7)
    {
        // Если препарат "По необходимости" - события не генерируем
        if (medication.Frequency == FrequencyKind.AsNeeded)
            return;

        // Начинаем с сегодняшнего дня (или с даты начала приёма, если она в будущем)
        var startDate = medication.StartDate.Date;
        if (startDate < DateTime.UtcNow.Date)
            startDate = DateTime.UtcNow.Date;

        // Берем время из настроек препарата (то, что ввел пользователь)
        var intakeTimes = medication.IntakeTimes;

        // Если пользователь не указал время (например, старые данные или пустой список), 
        // ставим дефолтное время (например, 09:00)
        if (intakeTimes == null || intakeTimes.Count == 0)
        {
            intakeTimes = new List<TimeOnly> { new TimeOnly(9, 0) };
        }

        var eventsToCreate = new List<DoseEvent>();

        // Проходим по дням вперёд
        for (int i = 0; i < daysAhead; i++)
        {
            var currentDate = startDate.AddDays(i);

            // Проверяем, подходит ли день под частоту
            if (!IsDayMatchingFrequency(medication, startDate, currentDate))
                continue;

            // Проверяем, не закончился ли курс
            if (medication.EndDate.HasValue && currentDate > medication.EndDate.Value.Date)
                break;

            // Создаём события на этот день для каждого указанного времени
            foreach (var time in intakeTimes)
            {
                // Пользователь вводит время по Екатеринбургу (MVP). Переводим в UTC для хранения в базе.
                var scheduledTime = currentDate.Add(time.ToTimeSpan()).Subtract(EkbOffset);
                 
                // Проверяем, нет ли уже такого события (защита от дублей)
                bool exists = await _context.DoseEvents.AnyAsync(e => 
                    e.MedicationId == medication.Id && 
                    e.ScheduledAt == scheduledTime);

                if (!exists)
                {
                    eventsToCreate.Add(new DoseEvent
                    {
                        UserId = medication.UserId!,
                        MedicationId = medication.Id,
                        ScheduledAt = scheduledTime,
                        Status = DoseEventStatus.Pending,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        if (eventsToCreate.Any())
        {
            _context.DoseEvents.AddRange(eventsToCreate);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Сгенерировано {eventsToCreate.Count} событий для препарата {medication.Name}");
        }
    }

    // Проверка, подходит ли текущий день под частоту (Каждый день, Каждые N дней и т.д.)
    private bool IsDayMatchingFrequency(Medication med, DateTime startDate, DateTime currentDate)
    {
        var daysDiff = (currentDate - startDate).Days;

        return med.Frequency switch
        {
            FrequencyKind.Daily => true,
            FrequencyKind.EveryNDays => daysDiff % med.Interval == 0,
            FrequencyKind.EveryNWeeks => daysDiff % (med.Interval * 7) == 0,
            FrequencyKind.EveryNMonths => 
                startDate.AddMonths(daysDiff / 30) == currentDate, // Упрощённо для месяцев
            _ => false
        };
    }
    
    // Удаляет все будущие (неотмеченные) события для препарата, чтобы пересоздать их с новым временем
    public async Task ClearFutureEventsForMedicationAsync(int medicationId)
    {
        var now = DateTime.UtcNow;
        var futureEvents = await _context.DoseEvents
            .Where(e => e.MedicationId == medicationId
                        && e.Status == DoseEventStatus.Pending
                        && e.ScheduledAt > now)
            .ToListAsync();

        if (futureEvents.Any())
        {
            _context.DoseEvents.RemoveRange(futureEvents);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Удалено {futureEvents.Count} будущих событий для препарата {medicationId}");
        }
    }
}