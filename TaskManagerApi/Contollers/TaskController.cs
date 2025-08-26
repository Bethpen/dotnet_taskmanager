using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.DTOs;
using TaskManagerApi.Services;

namespace TaskManagerApi.Contollers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Get all tasks with optional filtering, searching, and sorting
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasks([FromQuery] TaskQueryParams queryParams)
    {
        try
        {
            var tasks = await _taskService.GetTasksAsync(queryParams);
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while fetching tasks", error = ex.Message });
        }
    }

    /// <summary>
    /// Get a specific task by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskResponseDto>> GetTask(int id)
    {
        try
        {
            var task = await _taskService.GetTaskByIdAsync(id);

            if (task == null)
            {
                return NotFound(new { message = $"Task with ID {id} not found" });
            }

            return Ok(task);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while fetching the task", error = ex.Message });
        }
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TaskResponseDto>> CreateTask([FromBody] CreateTaskDto createTaskDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var task = await _taskService.CreateTaskAsync(createTaskDto);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the task", error = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<TaskResponseDto>> UpdateTask(int id, [FromBody] UpdateTaskDto updateTaskDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var task = await _taskService.UpdateTaskAsync(id, updateTaskDto);

            if (task == null)
            {
                return NotFound(new { message = $"Task with ID {id} not found" });
            }

            return Ok(task);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while updating the task", error = ex.Message });
        }
    }

    /// <summary>
    /// Toggle task completion status
    /// </summary>
    [HttpPatch("{id}/toggle")]
    public async Task<ActionResult<TaskResponseDto>> ToggleTaskCompletion(int id)
    {
        try
        {
            var task = await _taskService.ToggleTaskCompletionAsync(id);

            if (task == null)
            {
                return NotFound(new { message = $"Task with ID {id} not found" });
            }

            return Ok(task);
        }
        catch (Exception ex)
        {
            return StatusCode(500,
                new { message = "An error occurred while toggling task completion", error = ex.Message });
        }
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTask(int id)
    {
        try
        {
            var success = await _taskService.DeleteTaskAsync(id);

            if (!success)
            {
                return NotFound(new { message = $"Task with ID {id} not found" });
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while deleting the task", error = ex.Message });
        }
    }

    /// <summary>
    /// Bulk operations on multiple tasks
    /// </summary>
    [HttpPost("bulk")]
    public async Task<ActionResult> BulkOperation([FromBody] BulkOperationDto bulkOperation)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await _taskService.BulkOperationAsync(bulkOperation);
            return Ok(new { message = $"Bulk {bulkOperation.Operation} operation completed successfully" });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred during bulk operation", error = ex.Message });
        }
    }

    /// <summary>
    /// Reorder tasks
    /// </summary>
    [HttpPut("reorder")]
    public async Task<ActionResult> ReorderTasks([FromBody] ReorderTasksDto reorderDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await _taskService.ReorderTasksAsync(reorderDto.TaskOrders);
            return Ok(new { message = "Tasks reordered successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while reordering tasks", error = ex.Message });
        }
    }

    /// <summary>
    /// Get task statistics
    /// </summary>
    [HttpGet("stats")]
    public async Task<ActionResult<TaskStatsDto>> GetTaskStats()
    {
        try
        {
            var stats = await _taskService.GetTaskStatsAsync();
            return Ok(stats);
        }
        catch (Exception ex)
        {
            return StatusCode(500,
                new { message = "An error occurred while fetching task statistics", error = ex.Message });
        }
    }
}