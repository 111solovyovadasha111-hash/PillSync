using Microsoft.EntityFrameworkCore;
using PillSync.Api.Data;
using PillSync.Api.Models;
using PillSync.Api.Services;
using Xunit;

namespace PillSync.Tests;

public class EventServiceTests
{
    // Вспомогательный метод для создания базы в памяти
    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetOverdueCountAsync_ReturnsCorrectCount()
    {
        // Arrange (Подготовка)
        var context = GetInMemoryDbContext();
        var userId = "test-user";
        
        // Добавляем два события: одно просрочено (вчера), второе в будущем (завтра)
        context.DoseEvents.Add(new DoseEvent 
        { 
            UserId = userId, 
            ScheduledAt = DateTime.UtcNow.AddDays(-1), // Вчера
            Status = DoseEventStatus.Pending 
        });
        context.DoseEvents.Add(new DoseEvent 
        { 
            UserId = userId, 
            ScheduledAt = DateTime.UtcNow.AddDays(1), // Завтра
            Status = DoseEventStatus.Pending 
        });
        // Добавляем принятое событие (оно не должно считаться просроченным)
        context.DoseEvents.Add(new DoseEvent 
        { 
            UserId = userId, 
            ScheduledAt = DateTime.UtcNow.AddDays(-2), // Позавчера
            Status = DoseEventStatus.Taken 
        });
        
        await context.SaveChangesAsync();
        var service = new EventService(context);

        // Act (Действие)
        var count = await service.GetOverdueCountAsync(userId);

        // Assert (Проверка)
        // Ожидаем 1, так как только одно событие подходит под критерии (Pending и в прошлом)
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task MarkEventAsync_ReturnsFalse_WhenEventDoesNotBelongToUser()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var user1 = "user-1";
        var user2 = "user-2";
        
        var doseEvent = new DoseEvent 
        { 
            UserId = user2, // Событие принадлежит другому пользователю
            ScheduledAt = DateTime.UtcNow,
            Status = DoseEventStatus.Pending
        };
        context.DoseEvents.Add(doseEvent);
        await context.SaveChangesAsync();
        
        var service = new EventService(context);

        // Act
        // Пытаемся отметить чужое событие
        var result = await service.MarkEventAsync(user1, doseEvent.Id, "Taken");

        // Assert
        // Должно вернуться false (событие не найдено для этого пользователя)
        Assert.False(result);
    }
}