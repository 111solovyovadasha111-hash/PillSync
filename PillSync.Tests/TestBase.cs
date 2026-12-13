using Microsoft.EntityFrameworkCore;
using PillSync.Data;

namespace PillSync.Tests;

/// <summary>
/// Базовый класс для тестов, предоставляющий In-Memory базу данных.
/// </summary>
public static class TestBase
{
    /// <summary>
    /// Создает новый экземпляр AppDbContext, использующий базу данных в памяти.
    /// </summary>
    public static AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }
}