using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;

namespace TaskManagerApi.Services;

public class TaskService : ITaskService
{
    private readonly TaskDbContext _context;

    public TaskService(TaskDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskResponseDto>> GetTasksAsync(TaskQueryParams queryParams)
    {
        var query = _context.Tasks.AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(queryParams.Status))
        {
            switch (queryParams.Status.ToLower())
            {
                case "completed":
                    query = query.Where(t => t.Completed);
                    break;
                case "pending":
                    query = query.Where(t => !t.Completed);
                    break;
                // "all" - no filter needed
            }
        }

        // Apply search
        if (!string.IsNullOrEmpty(queryParams.Search))
        {
            var searchTerm = queryParams.Search.ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(searchTerm) ||
                                     (t.Description != null && t.Description.ToLower().Contains(searchTerm)));
        }

        // Apply category filter
        if (!string.IsNullOrEmpty(queryParams.Category))
        {
            query = query.Where(t => t.Category == queryParams.Category);
        }

        // Apply sorting
        query = queryParams.SortBy?.ToLower() switch
        {
            "oldest" => query.OrderBy(t => t.CreatedAt),
            "alphabetical" => query.OrderBy(t => t.Title),
            "duedate" => query.OrderBy(t => t.DueDate ?? DateTime.MaxValue),
            "order" => query.OrderBy(t => t.Order),
            _ => query.OrderByDescending(t => t.CreatedAt) // "newest" is default
        };

        // Apply pagination
        var skip = (queryParams.Page - 1) * queryParams.PageSize;
        query = query.Skip(skip).Take(queryParams.PageSize);

        var tasks = await query.ToListAsync();

        return tasks.Select(MapToResponseDto);
    }

    public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        return task == null ? null : MapToResponseDto(task);
    }

    public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto)
    {
        var maxOrder = await _context.Tasks.AnyAsync()
            ? await _context.Tasks.MaxAsync(t => t.Order)
            : 0;

        var task = new Models.Task
        {
            Title = createTaskDto.Title,
            Description = createTaskDto.Description,
            Category = createTaskDto.Category,
            DueDate = createTaskDto.DueDate,
            Completed = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Order = maxOrder + 1
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return MapToResponseDto(task);
    }

    public async Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return null;

        task.Title = updateTaskDto.Title;
        task.Description = updateTaskDto.Description;
        task.Completed = updateTaskDto.Completed;
        task.Category = updateTaskDto.Category;
        task.DueDate = updateTaskDto.DueDate;
        task.Order = updateTaskDto.Order;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToResponseDto(task);
    }

    public async Task<TaskResponseDto?> ToggleTaskCompletionAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return null;

        task.Completed = !task.Completed;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToResponseDto(task);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task BulkOperationAsync(BulkOperationDto bulkOperation)
    {
        if (!bulkOperation.TaskIds.Any())
            throw new ArgumentException("No task IDs provided");

        var tasks = await _context.Tasks
            .Where(t => bulkOperation.TaskIds.Contains(t.Id))
            .ToListAsync();

        switch (bulkOperation.Operation.ToLower())
        {
            case "complete":
                tasks.ForEach(t =>
                {
                    t.Completed = true;
                    t.UpdatedAt = DateTime.UtcNow;
                });
                break;
            case "incomplete":
                tasks.ForEach(t =>
                {
                    t.Completed = false;
                    t.UpdatedAt = DateTime.UtcNow;
                });
                break;
            case "delete":
                _context.Tasks.RemoveRange(tasks);
                break;
            default:
                throw new ArgumentException($"Invalid operation: {bulkOperation.Operation}");
        }

        await _context.SaveChangesAsync();
    }

    public async Task ReorderTasksAsync(List<TaskOrderDto> taskOrders)
    {
        var taskIds = taskOrders.Select(to => to.TaskId).ToList();
        var tasks = await _context.Tasks
            .Where(t => taskIds.Contains(t.Id))
            .ToListAsync();

        foreach (var taskOrder in taskOrders)
        {
            var task = tasks.FirstOrDefault(t => t.Id == taskOrder.TaskId);
            if (task != null)
            {
                task.Order = taskOrder.Order;
                task.UpdatedAt = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task<TaskStatsDto> GetTaskStatsAsync()
    {
        var tasks = await _context.Tasks.ToListAsync();
        var now = DateTime.UtcNow;

        var totalTasks = tasks.Count;
        var completedTasks = tasks.Count(t => t.Completed);
        var pendingTasks = tasks.Count(t => !t.Completed);
        var overdueTasks = tasks.Count(t => !t.Completed && t.DueDate.HasValue && t.DueDate < now);

        var completionRate = totalTasks > 0 ? (double)completedTasks / totalTasks * 100 : 0;

        return new TaskStatsDto
        {
            TotalTasks = totalTasks,
            CompletedTasks = completedTasks,
            PendingTasks = pendingTasks,
            OverdueTasks = overdueTasks,
            CompletionRate = Math.Round(completionRate, 2)
        };
    }

    private static TaskResponseDto MapToResponseDto(Models.Task task)
    {
        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Completed = task.Completed,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            Category = task.Category,
            DueDate = task.DueDate,
            Order = task.Order
        };
    }
}