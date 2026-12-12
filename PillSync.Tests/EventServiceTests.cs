//using PillSync.Models;
//using PillSync.Api.Services;

//namespace PillSync.Tests;

//public class EventServiceTests
//{
//    [Fact]
//    public async Task GetOverdueCountAsync_ReturnsCorrectCount()
//    {
//        // Arrange
//        var context = TestBase.CreateInMemoryDbContext();
//        var userId = "test-user";

//        // Добавляем два события: одно просрочено (вчера), второе в будущем (завтра)
//        context.DoseEvents.Add(new DoseEvent
//        {
//            UserId = userId,
//            ScheduledAt = DateTime.UtcNow.AddDays(-1), // Вчера
//            Status = DoseEventStatus.Pending
//        });
//        context.DoseEvents.Add(new DoseEvent
//        {
//            UserId = userId,
//            ScheduledAt = DateTime.UtcNow.AddDays(1), // Завтра
//            Status = DoseEventStatus.Pending
//        });
//        // Добавляем принятое событие (оно не должно считаться просроченным)
//        context.DoseEvents.Add(new DoseEvent
//        {
//            UserId = userId,
//            ScheduledAt = DateTime.UtcNow.AddDays(-2), // Позавчера
//            Status = DoseEventStatus.Taken
//        });

//        await context.SaveChangesAsync();
//        var service = new EventService(context);

//        // Act
//        var count = await service.GetOverdueCountAsync(userId);

//        // Assert
//        // Ожидаем 1, так как только одно событие подходит под критерии (Pending и в прошлом)
//        Assert.Equal(1, count);
//    }

//    [Fact]
//    public async Task MarkEventAsync_ReturnsFalse_WhenEventDoesNotBelongToUser()
//    {
//        // Arrange
//        var context = TestBase.CreateInMemoryDbContext();
//        var user1 = "user-1";
//        var user2 = "user-2";

//        var doseEvent = new DoseEvent
//        {
//            UserId = user2, // Событие принадлежит другому пользователю
//            ScheduledAt = DateTime.UtcNow,
//            Status = DoseEventStatus.Pending
//        };
//        context.DoseEvents.Add(doseEvent);
//        await context.SaveChangesAsync();

//        var service = new EventService(context);

//        // Act
//        // Пытаемся отметить чужое событие
//        var result = await service.MarkEventAsync(user1, doseEvent.Id, "Taken");

//        // Assert
//        // Должно вернуться false (событие не найдено для этого пользователя)
//        Assert.False(result);
//    }
//}