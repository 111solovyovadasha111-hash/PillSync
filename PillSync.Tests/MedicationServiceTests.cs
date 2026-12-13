using FluentAssertions;
using PillSync.Api.Services;
using PillSync.DTO;
using PillSync.Models;
using NUnit.Framework;

namespace PillSync.Tests;

/// <summary>
/// Тесты для <see cref="MedicationService"/>, проверяющие CRUD-логику и изоляцию данных.
/// </summary>
[TestFixture]
public class MedicationServiceTests
{
    private static MedicationService CreateService(Data.AppDbContext context)
    {
        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger<ScheduleService>.Instance;
        var scheduleService = new ScheduleService(context, logger);
        return new MedicationService(context, scheduleService);
    }

    /// <summary>
    /// Проверяет, что метод возвращает только препараты текущего пользователя.
    /// </summary>
    [Test]
    public async Task GetAllForUserAsync_ShouldReturnOnlyUserMedications()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();
        var user1 = "user-1";
        var user2 = "user-2";

        context.Medications.AddRange(
            new Medication { Name = "Med 1", UserId = user1 },
            new Medication { Name = "Med 2", UserId = user2 }
        );
        await context.SaveChangesAsync();

        var service = CreateService(context);

        // Act
        var meds = await service.GetAllForUserAsync(user1);

        // Assert
        meds.Should().HaveCount(1);
        meds.First().Name.Should().Be("Med 1");
    }

    /// <summary>
    /// Проверяет, что нельзя обновить препарат, принадлежащий другому пользователю.
    /// </summary>
    [Test]
    public async Task UpdateAsync_ShouldReturnFalse_WhenMedicationBelongsToAnotherUser()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();
        var user1 = "user-1";
        var user2 = "user-2";

        var med = new Medication { Name = "User 2 Med", UserId = user2 };
        context.Medications.Add(med);
        await context.SaveChangesAsync();

        var service = CreateService(context);
        var dto = new MedicationUpdateDto { Name = "Hacked!", StartDate = DateTime.UtcNow };

        // Act
        var result = await service.UpdateAsync(user1, med.Id, dto);

        // Assert
        result.Should().BeFalse();
        var dbMed = await context.Medications.FindAsync(med.Id);
        dbMed!.Name.Should().Be("User 2 Med");
    }

    /// <summary>
    /// Проверяет, что при создании препарата с датой окончания раньше даты начала выбрасывается исключение.
    /// </summary>
    [Test]
    public async Task CreateAsync_ShouldThrowArgumentException_WhenEndDateIsBeforeStartDate()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();
        var service = CreateService(context);
        var dto = new MedicationCreateDto
        {
            Name = "Test",
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(-1)
        };

        // Act & Assert
        await FluentActions.Invoking(() => service.CreateAsync("user", dto))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage("Дата окончания не может быть раньше даты начала.");
    }

    /// <summary>
    /// Проверяет, что нельзя удалить препарат, принадлежащий другому пользователю.
    /// </summary>
    [Test]
    public async Task DeleteAsync_ShouldReturnFalse_WhenMedicationBelongsToAnotherUser()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();
        var user1 = "user-1";
        var user2 = "user-2";

        var med = new Medication { Name = "User 2 Med", UserId = user2 };
        context.Medications.Add(med);
        await context.SaveChangesAsync();

        var service = CreateService(context);

        // Act
        var result = await service.DeleteAsync(user1, med.Id);

        // Assert
        result.Should().BeFalse();
        (await context.Medications.FindAsync(med.Id)).Should().NotBeNull();
    }
}