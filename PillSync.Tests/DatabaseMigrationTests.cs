using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using PillSync.Data;
using Testcontainers.PostgreSql;

namespace PillSync.NUnitTests;

[TestFixture]
[NonParallelizable]
public sealed class DatabaseMigrationTests
{
    private PostgreSqlContainer? _postgres;
    private string _connectionString = null!;

    [OneTimeSetUp]
    public async Task StartDatabaseAndApplyMigrations()
    {
        _postgres = new PostgreSqlBuilder()
            .WithImage("postgres:17-alpine")
            .WithDatabase("pillsync_test")
            .WithUsername("postgres")
            .WithPassword("test-only-password")
            .Build();

        await _postgres.StartAsync();
        _connectionString = _postgres.GetConnectionString();

        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    [OneTimeTearDown]
    public async Task StopDatabase()
    {
        if (_postgres is not null)
            await _postgres.DisposeAsync();
    }

    [Test]
    public async Task Migrations_apply_and_tables_can_be_queried()
    {
        await using var db = CreateDbContext();

        Assert.That(await db.Database.CanConnectAsync(), Is.True);
        Assert.That(
            (await db.Database.GetPendingMigrationsAsync()).ToArray(),
            Is.Empty);

        // Если таблицы нет или схема не соответствует модели,
        // запрос завершится ошибкой и тест провалится.
        _ = await db.Users.CountAsync();
        _ = await db.Medications.CountAsync();
        _ = await db.RegistrationCodeChallenges.CountAsync();
        _ = await db.PairInteractionCaches.CountAsync();
        _ = await db.MealRuleCaches.CountAsync();
        _ = await db.ProductInteractionCaches.CountAsync();
    }

    private AppDbContext CreateDbContext()
    {
        var migrationsAssembly = typeof(AppDbContext).Assembly.GetName().Name!;

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(
                _connectionString,
                npgsql => npgsql.MigrationsAssembly(migrationsAssembly))
            .Options;

        return new AppDbContext(options);
    }
}