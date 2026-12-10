using PillSync.Api.Models;

namespace PillSync.Api.Services;

public interface IScheduleService
{
    Task GenerateEventsForMedicationAsync(Medication medication, int daysAhead = 7);
    Task ClearFutureEventsForMedicationAsync(int medicationId);
}