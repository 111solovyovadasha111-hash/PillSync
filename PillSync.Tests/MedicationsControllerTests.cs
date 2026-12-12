//using Microsoft.EntityFrameworkCore;
//using PillSync.Data;
//using PillSync.Models;
//using PillSync.DTO;
//using PillSync.Api.Services;

//namespace PillSync.Tests;

//public class MedicationServiceTests
//{
//    private AppDbContext GetInMemoryDbContext()
//    {
//        var options = new DbContextOptionsBuilder<AppDbContext>()
//            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
//            .Options;
//        return new AppDbContext(options);
//    }

//    private MedicationService GetService(AppDbContext context)
//    {
//        // Создаем заглушку логгера для ScheduleService
//        var logger = Microsoft.Extensions.Logging.Abstractions.NullLogger<ScheduleService>.Instance;
//        var scheduleService = new ScheduleService(context, logger);
        
//        return new MedicationService(context, scheduleService);
//    }

//    [Fact]
//    public async Task GetAllForUserAsync_ReturnsOnlyCurrentUserMedications()
//    {
//        // Arrange
//        var context = GetInMemoryDbContext();
//        var user1Id = "user-1";
//        var user2Id = "user-2";

//        context.Medications.Add(new Medication { Name = "User 1 Med", UserId = user1Id });
//        context.Medications.Add(new Medication { Name = "User 2 Med", UserId = user2Id });
//        await context.SaveChangesAsync();

//        var service = GetService(context);

//        // Act
//        var medications = await service.GetAllForUserAsync(user1Id);

//        // Assert
//        Assert.Single(medications);
//        Assert.Equal("User 1 Med", medications.First().Name);
//    }

//    [Fact]
//    public async Task UpdateAsync_ReturnsFalse_WhenMedicationBelongsToAnotherUser()
//    {
//        // Arrange
//        var context = GetInMemoryDbContext();
//        var user1Id = "user-1";
//        var user2Id = "user-2";

//        var med = new Medication { Name = "User 2 Med", UserId = user2Id };
//        context.Medications.Add(med);
//        await context.SaveChangesAsync();

//        var service = GetService(context);
//        var updateDto = new MedicationUpdateDto { Name = "Hacked!", StartDate = DateTime.UtcNow };

//        // Act
//        var result = await service.UpdateAsync(user1Id, med.Id, updateDto);

//        // Assert
//        Assert.False(result);
        
//        // Проверяем, что препарат в базе не изменился
//        var dbMed = await context.Medications.FindAsync(med.Id);
//        Assert.Equal("User 2 Med", dbMed!.Name);
//    }
    
//    [Fact]
//    public async Task DeleteAsync_ReturnsFalse_WhenMedicationBelongsToAnotherUser()
//    {
//        // Arrange
//        var context = GetInMemoryDbContext();
//        var user1Id = "user-1";
//        var user2Id = "user-2";

//        var med = new Medication { Name = "User 2 Med", UserId = user2Id };
//        context.Medications.Add(med);
//        await context.SaveChangesAsync();

//        var service = GetService(context);

//        // Act
//        var result = await service.DeleteAsync(user1Id, med.Id);

//        // Assert
//        Assert.False(result);
        
//        // Проверяем, что препарат остался в базе
//        var dbMed = await context.Medications.FindAsync(med.Id);
//        Assert.NotNull(dbMed);
//    }
//}