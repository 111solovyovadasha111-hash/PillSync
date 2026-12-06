using PillSync.Api.Models.Dtos;

namespace PillSync.Api.Services;

public interface IEventService
{
    Task<List<DoseEventDto>> GetEventsForDateAsync(string userId, DateTime date);
    Task<bool> MarkEventAsync(string userId, int eventId, string status);
    
    //Получить количество просроченных приемов
    Task<int> GetOverdueCountAsync(string userId);
}