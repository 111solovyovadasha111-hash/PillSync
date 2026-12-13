using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using PillSync.Api.Handlers;
using PillSync.Api.Services;
using PillSync.DTO;
using PillSync.Models;
using NUnit.Framework;

namespace PillSync.Tests;

/// <summary>
/// Тесты для <see cref="AuthHandler"/>, проверяющие логику отправки кодов и входа.
/// </summary>
[TestFixture]
public class AuthHandlerTests
{
    /// <summary>
    /// Проверяет, что при отправке кода регистрации вызывается сервис почты и код сохраняется в БД.
    /// </summary>
    [Test]
    public async Task SendRegistrationCodeAsync_ShouldCallEmailSender_AndSaveCode()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();

        var mockEmailSender = new Mock<IEmailSender>();
        mockEmailSender
            .Setup(x => x.SendRegistrationCodeAsync(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        var mockUserManager = new Mock<UserManager<AppUser>>(
            Mock.Of<IUserStore<AppUser>>(), null, null, null, null, null, null, null, null);
        mockUserManager
            .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((AppUser?)null);

        var mockConfiguration = new Mock<IConfiguration>();
        var mockLogger = new Mock<ILogger<AuthHandler>>();
        var mockCodeHasher = new Mock<IPasswordHasher<RegistrationCode>>();
        mockCodeHasher
            .Setup(x => x.HashPassword(It.IsAny<RegistrationCode>(), It.IsAny<string>()))
            .Returns("fake-hash");

        var handler = new AuthHandler(
            mockUserManager.Object, mockConfiguration.Object, context,
            mockEmailSender.Object, mockCodeHasher.Object, mockLogger.Object);

        var dto = new SendRegistrationCodeDto { Email = "test@example.com" };

        // Act
        var (success, message) = await handler.SendRegistrationCodeAsync(dto);

        // Assert
        success.Should().BeTrue();
        message.Should().NotBeNull();
        mockEmailSender.Verify(x => x.SendRegistrationCodeAsync(dto.Email, It.IsAny<string>()), Times.Once);

        var savedChallenge = context.RegistrationCodeChallenges.FirstOrDefault();
        savedChallenge.Should().NotBeNull();
        savedChallenge!.NormalizedEmail.Should().Be(dto.Email.ToUpperInvariant());
        savedChallenge.CodeHash.Should().Be("fake-hash");
    }

    /// <summary>
    /// Проверяет, что при входе несуществующего пользователя возвращается ошибка и null-токен.
    /// </summary>
    [Test]
    public async Task LoginAsync_ShouldReturnNullToken_WhenUserDoesNotExist()
    {
        // Arrange
        await using var context = TestBase.CreateInMemoryDbContext();
        var mockUserManager = new Mock<UserManager<AppUser>>(
            Mock.Of<IUserStore<AppUser>>(), null, null, null, null, null, null, null, null);
        mockUserManager
            .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((AppUser?)null);

        var handler = new AuthHandler(
            mockUserManager.Object, new Mock<IConfiguration>().Object, context,
            new Mock<IEmailSender>().Object, new Mock<IPasswordHasher<RegistrationCode>>().Object,
            new Mock<ILogger<AuthHandler>>().Object);

        var dto = new LoginDto { Email = "none@test.com", Password = "pass" };

        // Act
        var (token, error) = await handler.LoginAsync(dto);

        // Assert
        token.Should().BeNull();
        error.Should().Be("Неверный email или пароль.");
    }
}