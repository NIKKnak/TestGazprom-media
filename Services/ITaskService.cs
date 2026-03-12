using TestGazprom_media.Services.Dtos;

namespace TestGazprom_media.Services;

public interface ITaskService
{
    Task<(IReadOnlyCollection<TaskListItemDto> Items, int TotalCount)> GetAsync(TaskQueryParameters query, CancellationToken cancellationToken = default);
    Task<TaskListItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskListItemDto> CreateAsync(TaskCreateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskListItemDto?> UpdateAsync(int id, TaskUpdateDto dto, CancellationToken cancellationToken = default);
    Task<TaskListItemDto?> ChangeStatusAsync(int id, TaskStatusChangeDto dto, CancellationToken cancellationToken = default);
}

