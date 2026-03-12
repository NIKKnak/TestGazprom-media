using Microsoft.EntityFrameworkCore;
using TestGazprom_media.Domain;
using TestGazprom_media.Repositories;
using TestGazprom_media.Services.Dtos;

namespace TestGazprom_media.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<(IReadOnlyCollection<TaskListItemDto> Items, int TotalCount)> GetAsync(TaskQueryParameters query, CancellationToken cancellationToken = default)
    {
        var q = _repository.Query();

        if (query.Status.HasValue)
        {
            q = q.Where(t => t.Status == query.Status.Value);
        }

        if (query.Priority.HasValue)
        {
            q = q.Where(t => t.Priority == query.Priority.Value);
        }

        var totalCount = await q.CountAsync(cancellationToken);

        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;
        var skip = (pageNumber - 1) * pageSize;

        var items = await q
            .OrderByDescending(t => t.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .Select(t => new TaskListItemDto(
                t.Id,
                t.Title,
                t.Description,
                t.Status,
                t.Priority,
                t.CreatedAt,
                t.UpdatedAt))
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<TaskListItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _repository.GetByIdAsync(id, cancellationToken);
        return task is null ? null : Map(task);
    }

    public async Task<TaskListItemDto> CreateAsync(TaskCreateDto dto, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = Domain.TaskStatus.Open,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _repository.AddAsync(task, cancellationToken);
        return Map(task);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        await _repository.DeleteAsync(existing, cancellationToken);
        return true;
    }

    public async Task<TaskListItemDto?> UpdateAsync(int id, TaskUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        existing.Title = dto.Title;
        existing.Description = dto.Description;
        existing.Priority = dto.Priority;
        existing.Status = dto.Status;
        existing.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(existing, cancellationToken);

        return Map(existing);
    }

    public async Task<TaskListItemDto?> ChangeStatusAsync(int id, TaskStatusChangeDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        existing.Status = dto.Status;
        existing.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(existing, cancellationToken);

        return Map(existing);
    }

    private static TaskListItemDto Map(TaskItem task) =>
        new(task.Id, task.Title, task.Description, task.Status, task.Priority, task.CreatedAt, task.UpdatedAt);
}

