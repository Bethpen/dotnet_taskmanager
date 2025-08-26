using TaskManagerApi.DTOs;

namespace TaskManagerApi.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskResponseDto>> GetTasksAsync(TaskQueryParams queryParams);
    Task<TaskResponseDto?> GetTaskByIdAsync(int id);
    Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto);
    Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto);
    Task<TaskResponseDto?> ToggleTaskCompletionAsync(int id);
    Task<bool> DeleteTaskAsync(int id);
    Task BulkOperationAsync(BulkOperationDto bulkOperation);
    Task ReorderTasksAsync(List<TaskOrderDto> taskOrders);
    Task<TaskStatsDto> GetTaskStatsAsync();
}