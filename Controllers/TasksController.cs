using Microsoft.AspNetCore.Mvc;
using TestGazprom_media.Domain;
using TestGazprom_media.Services;
using TestGazprom_media.Services.Dtos;

namespace TestGazprom_media.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<TaskListItemDto>>> GetAsync(
        [FromQuery] Domain.TaskStatus? status,
        [FromQuery] int? priority,
        [FromQuery] int pageNumber = 1, // номер страницы по умолчанию
        [FromQuery] int pageSize = 20, // размер страницы по умолчанию
        CancellationToken cancellationToken = default)
    {
        var query = new TaskQueryParameters
        {
            Status = status,
            Priority = priority,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var (items, totalCount) = await _taskService.GetAsync(query, cancellationToken);

        var response = new PagedResponse<TaskListItemDto>(items, totalCount, pageNumber, pageSize);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskListItemDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _taskService.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskListItemDto>> CreateAsync([FromBody] TaskCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var created = await _taskService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskListItemDto>> UpdateAsync(int id, [FromBody] TaskUpdateDto dto, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var updated = await _taskService.UpdateAsync(id, dto, cancellationToken);
        if (updated is null)
        {
            return NotFound();
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _taskService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id:int}/change-status")]
    public async Task<ActionResult<TaskListItemDto>> ChangeStatusAsync(int id, [FromBody] TaskStatusChangeDto dto, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var updated = await _taskService.ChangeStatusAsync(id, dto, cancellationToken);
        if (updated is null)
        {
            return NotFound();
        }

        return Ok(updated);
    }
}

public record PagedResponse<T>(
    IReadOnlyCollection<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize);

