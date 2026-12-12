//using Moq;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Logging;
//using PillSync.Api.Controllers;
//using PillSync.Models;
//using PillSync.DTO;
//using PillSync.Api.Services;

//namespace PillSync.Tests;

//public class AuthControllerTests
//{
//    [Fact]
//    public async Task SendRegistrationCode_ShouldCallEmailSender_AndSaveCodeToDb()
//    {
//        // Arrange (подготовка)
//        var context = TestBase.CreateInMemoryDbContext();
        
//        // Мокаем сервис отправки почты
//        var mockEmailSender = new Mock<IEmailSender>();
//        // Говорим: "Когда попросят отправить письмо, просто верни успех (Task.CompletedTask)"
//        mockEmailSender
//            .Setup(x => x.SendRegistrationCodeAsync(It.IsAny<string>(), It.IsAny<string>()))
//            .Returns(Task.CompletedTask);

//        // Мокаем UserManager (он нужен контроллеру, но для этого теста мы его не используем по назначению)
//        // Нам нужно сказать ему, что такого пользователя нет, чтобы контроллер начал генерировать код
//        var mockUserManager = new Mock<UserManager<AppUser>>(
//            Mock.Of<IUserStore<AppUser>>(), null, null, null, null, null, null, null, null);
//        mockUserManager
//            .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
//            .ReturnsAsync((AppUser?)null); // Пользователь не найден

//        // Мокаем Configuration (нужен для JWT ключа, но в этом методе не используется)
//        var mockConfiguration = new Mock<IConfiguration>();

//        // Мокаем логгер (просто чтобы не было null)
//        var mockLogger = new Mock<ILogger<AuthController>>();

//        // Мокаем хешер для кодов
//        var mockCodeHasher = new Mock<IPasswordHasher<RegistrationCode>>();
//        mockCodeHasher
//            .Setup(x => x.HashPassword(It.IsAny<RegistrationCode>(), It.IsAny<string>()))
//            .Returns("fake-hash-123");

//        // Собираем контроллер, передавая ему все моки
//        var controller = new AuthController(
//            mockUserManager.Object,
//            mockConfiguration.Object,
//            context,
//            mockEmailSender.Object,
//            mockCodeHasher.Object,
//            mockLogger.Object);

//        var dto = new SendRegistrationCodeDto { Email = "test@example.com" };
        
//        // Act
//        var result = await controller.SendRegistrationCode(dto);
        
//        // Проверяем, что контроллер вернул 200 OK
//        Assert.IsType<OkObjectResult>(result);

//        // Проверяем, что метод отправки почты был вызван ровно 1 раз
//        mockEmailSender.Verify(
//            x => x.SendRegistrationCodeAsync(dto.Email, It.IsAny<string>()), 
//            Times.Once);

//        // Проверяем, что в базу (In-Memory) реально записался код
//        var savedChallenge = context.RegistrationCodeChallenges.FirstOrDefault();
//        Assert.NotNull(savedChallenge); // Код есть
//        Assert.Equal(dto.Email.ToUpperInvariant(), savedChallenge.NormalizedEmail);
//        Assert.Equal("fake-hash-123", savedChallenge.CodeHash); // Проверяем, что мок-хешер сработал
//    }
//}