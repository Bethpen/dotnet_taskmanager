
namespace TaskManagerApi.DTOs;

public class ReorderTasksDto
{
    public List<TaskOrderDto> TaskOrders { get; set; } = new();
}