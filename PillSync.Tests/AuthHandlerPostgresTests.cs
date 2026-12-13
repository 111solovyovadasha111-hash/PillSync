using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NUnit.Framework;
using Testcontainers.PostgreSql;

using PillSync.Api.Handlers;
using PillSync.Api.Services;
using PillSync.Data;
using PillSync.Data.Migrations;
using PillSync.DTO;
using PillSync.Models;

namespace PillSync.Tests;

[TestFixture]
[NonParallelizable]
public sealed class AuthHandlerPostgresTests
{
    private readonly PostgreSqlContainer _postgres =
        new PostgreSqlBuilder()
            .WithImage("postgres:17-alpine")
            .WithDatabase("pillsync_test")
            .WithUsername("postgres")
            .WithPassword("test-password")
            .Build();

    private ServiceProvider? _services;

    private ServiceProvider Services =>
        _services ?? throw new InvalidOperationException(
            "Сервисы теста ещё не настроены.");

    [OneTimeSetUp]
    public async Task StartDatabase()
    {
        await _postgres.StartAsync();

        var services = new ServiceCollection();

        services.AddLogging();

        // Указываем сборку, в которой находятся миграции.
        var migrationsAssembly =
            typeof(AddProductInteractionCache).Assembly.GetName().Name!;

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                _postgres.GetConnectionString(),
                npgsql => npgsql.MigrationsAssembly(migrationsAssembly)));

        services
            .AddIdentityCore<AppUser>()
            .AddEntityFrameworkStores<AppDbContext>();

        services.AddScoped<
            IPasswordHasher<RegistrationCode>,
            PasswordHasher<RegistrationCode>>();

        // Для этих тестов JWT-конфигурация не нужна,
        // но IConfiguration требуется конструктору AuthHandler.
        services.AddSingleton<IConfiguration>(
            new ConfigurationBuilder().Build());

        // Fake сохраняет код в памяти и не отправляет настоящее письмо.
        services.AddScoped<FakeEmailSender>();
        services.AddScoped<IEmailSender>(provider =>
            provider.GetRequiredService<FakeEmailSender>());

        services.AddScoped<AuthHandler>();

        _services = services.BuildServiceProvider();

        await using var scope = Services.CreateAsyncScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        Assert.That(await db.Database.CanConnectAsync(), Is.True);

        // Миграции применяются к временному PostgreSQL-контейнеру.
        await db.Database.MigrateAsync();

        // Проверяем, что после миграций не осталось ожидающих.
        Assert.That(
            await db.Database.GetPendingMigrationsAsync(),
            Is.Empty);

        // Проверяем, что основные таблицы действительно доступны.
        // Эти проверки заменяют отдельный DatabaseMigrationTests.cs.
        _ = await db.Users.CountAsync();
        _ = await db.Medications.CountAsync();
        _ = await db.RegistrationCodeChallenges.CountAsync();
        _ = await db.PairInteractionCaches.CountAsync();
        _ = await db.MealRuleCaches.CountAsync();
        _ = await db.ProductInteractionCaches.CountAsync();
    }

    [OneTimeTearDown]
    public async Task StopDatabase()
    {
        try
        {
            if (_services is not null)
                await _services.DisposeAsync();
        }
        finally
        {
            await _postgres.DisposeAsync();
        }
    }

    [Test]
    public async Task SendRegistrationCode_StoresHashAndCallsEmailSender()
    {
        await using var scope = Services.CreateAsyncScope();

        var provider = scope.ServiceProvider;
        var email = NewEmail();

        var handler = provider.GetRequiredService<AuthHandler>();
        var sender = provider.GetRequiredService<FakeEmailSender>();
        var db = provider.GetRequiredService<AppDbContext>();

        var (success, message) =
            await handler.SendRegistrationCodeAsync(
                new SendRegistrationCodeDto { Email = email });

        Assert.That(success, Is.True, message);
        Assert.That(sender.Messages, Has.Count.EqualTo(1));
        Assert.That(sender.Messages[0].Email, Is.EqualTo(email));

        var challenge = await db.RegistrationCodeChallenges
            .SingleAsync(x =>
                x.NormalizedEmail == email.ToUpperInvariant());

        // В базе хранится хеш, а не код из письма.
        Assert.That(
            challenge.CodeHash,
            Is.Not.EqualTo(sender.Messages[0].Code));

        var hasher = provider
            .GetRequiredService<IPasswordHasher<RegistrationCode>>();

        var verification = hasher.VerifyHashedPassword(
            challenge,
            challenge.CodeHash,
            sender.Messages[0].Code);

        Assert.That(
            verification,
            Is.Not.EqualTo(PasswordVerificationResult.Failed));
    }

    [Test]
    public async Task RegisterAsync_WithCorrectCode_CreatesUserAndConsumesCode()
    {
        await using var scope = Services.CreateAsyncScope();

        var provider = scope.ServiceProvider;
        var email = NewEmail();

        var handler = provider.GetRequiredService<AuthHandler>();
        var sender = provider.GetRequiredService<FakeEmailSender>();

        await handler.SendRegistrationCodeAsync(
            new SendRegistrationCodeDto { Email = email });

        var code = sender.Messages.Single().Code;

        var (success, error) = await handler.RegisterAsync(new RegisterDto
        {
            Email = email,
            Code = code,
            Password = "PillSyncTest123!"
        });

        Assert.That(
            success,
            Is.True,
            error ?? "Регистрация не прошла.");

        var userManager =
            provider.GetRequiredService<UserManager<AppUser>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.That(user, Is.Not.Null);
        Assert.That(user!.EmailConfirmed, Is.True);

        var db = provider.GetRequiredService<AppDbContext>();

        var challengeExists =
            await db.RegistrationCodeChallenges.AnyAsync(x =>
                x.NormalizedEmail == email.ToUpperInvariant());

        Assert.That(challengeExists, Is.False);
    }

    [Test]
    public async Task RegisterAsync_WithWrongCode_IncrementsFailedAttempts()
    {
        await using var scope = Services.CreateAsyncScope();

        var provider = scope.ServiceProvider;
        var email = NewEmail();

        var handler = provider.GetRequiredService<AuthHandler>();
        var sender = provider.GetRequiredService<FakeEmailSender>();
        var db = provider.GetRequiredService<AppDbContext>();

        await handler.SendRegistrationCodeAsync(
            new SendRegistrationCodeDto { Email = email });

        var correctCode = sender.Messages.Single().Code;
        var wrongCode = correctCode == "00000" ? "00001" : "00000";

        var (success, error) = await handler.RegisterAsync(new RegisterDto
        {
            Email = email,
            Code = wrongCode,
            Password = "PillSyncTest123!"
        });

        Assert.That(success, Is.False);
        Assert.That(error, Is.EqualTo("Неверный код."));

        var challenge = await db.RegistrationCodeChallenges
            .SingleAsync(x =>
                x.NormalizedEmail == email.ToUpperInvariant());

        Assert.That(challenge.FailedAttempts, Is.EqualTo(1));
    }

    [Test]
    public async Task RegisterAsync_WithExpiredCode_IsRejected()
    {
        await using var scope = Services.CreateAsyncScope();

        var provider = scope.ServiceProvider;
        var email = NewEmail();

        var handler = provider.GetRequiredService<AuthHandler>();
        var sender = provider.GetRequiredService<FakeEmailSender>();
        var db = provider.GetRequiredService<AppDbContext>();

        await handler.SendRegistrationCodeAsync(
            new SendRegistrationCodeDto { Email = email });

        var code = sender.Messages.Single().Code;

        var challenge = await db.RegistrationCodeChallenges
            .SingleAsync(x =>
                x.NormalizedEmail == email.ToUpperInvariant());

        challenge.ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-1);
        await db.SaveChangesAsync();

        var (success, error) = await handler.RegisterAsync(new RegisterDto
        {
            Email = email,
            Code = code,
            Password = "PillSyncTest123!"
        });

        Assert.That(success, Is.False);
        Assert.That(error, Is.Not.Null.And.Not.Empty);

        var userManager =
            provider.GetRequiredService<UserManager<AppUser>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.That(user, Is.Null);
    }

    [Test]
    public async Task SendRegistrationCode_SecondRequestWithinMinute_IsRateLimited()
    {
        await using var scope = Services.CreateAsyncScope();

        var provider = scope.ServiceProvider;
        var email = NewEmail();

        var handler = provider.GetRequiredService<AuthHandler>();
        var sender = provider.GetRequiredService<FakeEmailSender>();

        var dto = new SendRegistrationCodeDto { Email = email };

        var (firstSuccess, firstMessage) =
            await handler.SendRegistrationCodeAsync(dto);

        var (secondSuccess, secondMessage) =
            await handler.SendRegistrationCodeAsync(dto);

        Assert.That(firstSuccess, Is.True, firstMessage);
        Assert.That(secondSuccess, Is.False, secondMessage);
        Assert.That(sender.Messages, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task SendRegistrationCode_WhenEmailFails_RemovesChallenge()
    {
        await using var scope = Services.CreateAsyncScope();

        var provider = scope.ServiceProvider;
        var email = NewEmail();

        var handler = provider.GetRequiredService<AuthHandler>();
        var sender = provider.GetRequiredService<FakeEmailSender>();
        var db = provider.GetRequiredService<AppDbContext>();

        sender.ExceptionToThrow =
            new InvalidOperationException("Fake SMTP error");

        var (success, _) = await handler.SendRegistrationCodeAsync(
            new SendRegistrationCodeDto { Email = email });

        Assert.That(success, Is.False);

        var challengeExists =
            await db.RegistrationCodeChallenges.AnyAsync(x =>
                x.NormalizedEmail == email.ToUpperInvariant());

        Assert.That(challengeExists, Is.False);
    }

    private static string NewEmail()
    {
        return $"test-{Guid.NewGuid():N}@example.com";
    }

    /// <summary>
    /// Подмена отправителя: запоминает код, но не обращается к SMTP.
    /// </summary>
    private sealed class FakeEmailSender : IEmailSender
    {
        public List<(string Email, string Code)> Messages { get; } = new();

        public Exception? ExceptionToThrow { get; set; }

        public Task SendRegistrationCodeAsync(string email, string code)
        {
            if (ExceptionToThrow is not null)
                return Task.FromException(ExceptionToThrow);

            Messages.Add((email, code));
            return Task.CompletedTask;
        }
    }
}