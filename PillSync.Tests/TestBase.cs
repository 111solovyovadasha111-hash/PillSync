using Microsoft.EntityFrameworkCore;
using PillSync.Data.Data;

namespace PillSync.Tests;

public static class TestBase
{
    // Вспомогательный метод для создания базы в памяти
    public static AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }
}