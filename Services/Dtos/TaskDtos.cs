using System.ComponentModel.DataAnnotations;
using TestGazprom_media.Domain;

namespace TestGazprom_media.Services.Dtos;

public record TaskCreateDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; init; } = null!;

    [MaxLength(4000)]
    public string? Description { get; init; }

    public int Priority { get; init; } = 0;
}

public record TaskUpdateDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; init; } = null!;

    [MaxLength(4000)]
    public string? Description { get; init; }

    public int Priority { get; init; }

    public Domain.TaskStatus Status { get; init; }
}

public record TaskStatusChangeDto
{
    [Required]
    public Domain.TaskStatus Status { get; init; }
}

public record TaskQueryParameters
{
    public Domain.TaskStatus? Status { get; init; }
    public int? Priority { get; init; }

    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public record TaskListItemDto(
    int Id,
    string Title,
    string? Description,
    Domain.TaskStatus Status,
    int Priority,
    DateTime CreatedAt,
    DateTime UpdatedAt);

