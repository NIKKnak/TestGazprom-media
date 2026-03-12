using Microsoft.EntityFrameworkCore;
using TestGazprom_media.Data;
using TestGazprom_media.Domain;
using TestGazprom_media.Repositories;
using TestGazprom_media.Services;
using TestGazprom_media.Services.Dtos;

namespace TestGazprom_media.Tests;

public class TaskServiceTests
{
    private static (TaskService Service, AppDbContext DbContext) CreateService()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var dbContext = new AppDbContext(options);
        var repository = new TaskRepository(dbContext);
        var service = new TaskService(repository);
        return (service, dbContext);
    }

    [Fact]
    public async Task CreateDefaultStatusAsync()
    {
        var (service, dbContext) = CreateService();

        var dto = new TaskCreateDto
        {
            Title = "Test",
            Description = "Desc",
            Priority = 5
        };

        var created = await service.CreateAsync(dto);

        Assert.Equal(Domain.TaskStatus.Open, created.Status);
        Assert.Equal(5, created.Priority);
        Assert.Equal("Test", created.Title);
        Assert.True(created.CreatedAt <= DateTime.UtcNow);
        Assert.True(created.UpdatedAt <= DateTime.UtcNow);

        var entity = await dbContext.Tasks.FirstOrDefaultAsync();
        Assert.NotNull(entity);
        Assert.Equal(Domain.TaskStatus.Open, entity!.Status);
    }

    [Fact]
    public async Task ChangeUpdatesStatusAsync()
    {
        var (service, dbContext) = CreateService();

        var entity = new TaskItem
        {
            Title = "Existing",
            Status = Domain.TaskStatus.Open,
            Priority = 1,
            CreatedAt = DateTime.UtcNow.AddMinutes(-10),
            UpdatedAt = DateTime.UtcNow.AddMinutes(-10)
        };
        dbContext.Tasks.Add(entity);
        await dbContext.SaveChangesAsync();

        var dto = new TaskStatusChangeDto { Status = Domain.TaskStatus.Done };

        var beforeUpdate = entity.UpdatedAt;
        var updated = await service.ChangeStatusAsync(entity.Id, dto);

        Assert.NotNull(updated);
        Assert.Equal(Domain.TaskStatus.Done, updated!.Status);
        Assert.True(updated.UpdatedAt > beforeUpdate);
    }

}

