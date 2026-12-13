using System.Threading.Tasks;

using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

using PillSync.Api.Handlers;
using PillSync.Api.Services;
using PillSync.DTO;
using PillSync.Models;

namespace PillSync.Tests;

[TestFixture]
public sealed class AuthHandlerLoginTests
{
    [Test]
    public async Task LoginAsync_ShouldReturnNullToken_WhenUserDoesNotExist()
    {
        await using var context = TestBase.CreateInMemoryDbContext();

        var mockUserManager = new Mock<UserManager<AppUser>>(
            Mock.Of<IUserStore<AppUser>>(),
            null, null, null, null, null, null, null, null);

        mockUserManager
            .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((AppUser?)null);

        var handler = new AuthHandler(
            mockUserManager.Object,
            new Mock<IConfiguration>().Object,
            context,
            new Mock<IEmailSender>().Object,
            new Mock<IPasswordHasher<RegistrationCode>>().Object,
            new Mock<ILogger<AuthHandler>>().Object);

        var dto = new LoginDto
        {
            Email = "none@test.com",
            Password = "pass"
        };

        var (token, error) = await handler.LoginAsync(dto);

        token.Should().BeNull();
        error.Should().Be("Неверный email или пароль.");
    }
}