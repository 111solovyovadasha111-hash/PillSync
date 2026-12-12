using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using PillSync.Data;
using PillSync.Data.Migrations;

namespace PillSync.NUnitTests;

[TestFixture]
[NonParallelizable]
public sealed class DatabaseMigrationTests
{
    [Test]
    public async Task Migrations_apply_and_tables_can_be_queried()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("PILLSYNC_TEST_CONNECTION");

        Assert.That(
            connectionString,
            Is.Not.Null.And.Not.Empty,
            "Сначала задай переменную PILLSYNC_TEST_CONNECTION в CMD.");

        var migrationsAssembly =
            typeof(AddProductInteractionCache).Assembly.GetName().Name!;

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(
                connectionString!,
                npgsql => npgsql.MigrationsAssembly(migrationsAssembly))
            .Options;

        await using var db = new AppDbContext(options);

        Assert.That(await db.Database.CanConnectAsync(), Is.True);

        // Применяет миграции только к pillsync_nunit_test.
        await db.Database.MigrateAsync();

        var pending = await db.Database.GetPendingMigrationsAsync();
        Assert.That(pending, Is.Empty);

        _ = await db.Users.CountAsync();
        _ = await db.Medications.CountAsync();
        _ = await db.RegistrationCodeChallenges.CountAsync();
        _ = await db.PairInteractionCaches.CountAsync();
        _ = await db.MealRuleCaches.CountAsync();
        _ = await db.ProductInteractionCaches.CountAsync();
    }
}