using FluentAssertions;
using Moq;
using PillSync.Api.Handlers;
using PillSync.Api.Services;
using PillSync.DTO;
using NUnit.Framework;

namespace PillSync.Tests;

/// <summary>
/// Тесты для <see cref="MedicationsHandler"/>, проверяющие интеграцию с валидацией.
/// </summary>
[TestFixture]
public class MedicationsHandlerTests
{
    /// <summary>
    /// Проверяет, что при невалидных данных обработчик возвращает список ошибок.
    /// </summary>
    [Test]
    public async Task CreateAsync_ShouldReturnErrors_WhenDtoIsInvalid()
    {
        // Arrange
        var mockService = new Mock<IMedicationService>();
        var mockValidator = new Mock<FluentValidation.IValidator<MedicationCreateDto>>();
        mockValidator
            .Setup(x => x.ValidateAsync(It.IsAny<MedicationCreateDto>(), default))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult(new[]
            {
                new FluentValidation.Results.ValidationFailure("Name", "Название обязательно")
            }));

        var handler = new MedicationsHandler(mockService.Object, mockValidator.Object, null!);
        var dto = new MedicationCreateDto();

        // Act
        var (result, errors) = await handler.CreateAsync("user", dto);

        // Assert
        result.Should().BeNull();
        errors.Should().NotBeNull();
        errors.Should().Contain("Название обязательно");
    }
}