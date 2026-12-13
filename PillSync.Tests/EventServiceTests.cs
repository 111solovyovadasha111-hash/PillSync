using FluentAssertions;
using PillSync.Api.Services;
using PillSync.Models;
using NUnit.Framework;

namespace PillSync.Tests;

/// <summary>
/// Тесты для <see cref="EventService"/>, проверяющие логику работы с событиями приема.
/// </summary>
[TestFixture]
public class EventServiceTests
{
    /// <summary>
    /// Проверяет, что метод корректно считает количество просроченных приемов.
    /// </summary>
    [Test]
    public async Task GetOverdueCountAsync_ShouldReturnCorrectCount()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();
        var userId = "test-user";

        context.DoseEvents.AddRange(
            new DoseEvent { UserId = userId, ScheduledAt = DateTime.UtcNow.AddDays(-1), Status = DoseEventStatus.Pending },
            new DoseEvent { UserId = userId, ScheduledAt = DateTime.UtcNow.AddDays(1), Status = DoseEventStatus.Pending },
            new DoseEvent { UserId = userId, ScheduledAt = DateTime.UtcNow.AddDays(-2), Status = DoseEventStatus.Taken }
        );
        await context.SaveChangesAsync();

        var service = new EventService(context);

        // Act
        var count = await service.GetOverdueCountAsync(userId);

        // Assert
        count.Should().Be(1);
    }

    /// <summary>
    /// Проверяет, что пользователь не может отметить чужое событие приема.
    /// </summary>
    [Test]
    public async Task MarkEventAsync_ShouldReturnFalse_WhenEventBelongsToAnotherUser()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();
        var user1 = "user-1";
        var user2 = "user-2";

        var doseEvent = new DoseEvent
        {
            UserId = user2,
            ScheduledAt = DateTime.UtcNow,
            Status = DoseEventStatus.Pending
        };
        context.DoseEvents.Add(doseEvent);
        await context.SaveChangesAsync();

        var service = new EventService(context);

        // Act
        var result = await service.MarkEventAsync(user1, doseEvent.Id, "Taken");

        // Assert
        result.Should().BeFalse();
    }

    /// <summary>
    /// Проверяет, что при передаче некорректного статуса выбрасывается ArgumentException.
    /// </summary>
    [Test]
    public async Task MarkEventAsync_ShouldThrowArgumentException_WhenStatusIsInvalid()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();
        var service = new EventService(context);

        // Act & Assert
        await FluentActions.Invoking(() => service.MarkEventAsync("user", 1, "InvalidStatus"))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage("Некорректный статус*");
    }

    /// <summary>
    /// Проверяет, что метод возвращает события только за указанную дату (с учетом часового пояса).
    /// </summary>
    [Test]
    public async Task GetEventsForDateAsync_ShouldReturnEventsOnlyForSpecifiedDate()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();
        var userId = "test-user";
        var targetDate = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc);

        var med = new Medication { UserId = userId, Name = "Test" };
        context.Medications.Add(med);
        await context.SaveChangesAsync();

        context.DoseEvents.AddRange(
            new DoseEvent { UserId = userId, MedicationId = med.Id, ScheduledAt = targetDate.AddHours(8 - 5), Status = DoseEventStatus.Pending },
            new DoseEvent { UserId = userId, MedicationId = med.Id, ScheduledAt = targetDate.AddDays(1), Status = DoseEventStatus.Pending }
        );
        await context.SaveChangesAsync();

        var service = new EventService(context);

        // Act
        var events = await service.GetEventsForDateAsync(userId, targetDate);

        // Assert
        events.Should().HaveCount(1);
        events.First().ScheduledAt.Should().Be(targetDate.AddHours(8));
    }
}