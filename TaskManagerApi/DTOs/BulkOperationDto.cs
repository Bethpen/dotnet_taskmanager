namespace TaskManagerApi.DTOs;

public class BulkOperationDto
{
    public List<int> TaskIds { get; set; } = new();
    public string Operation { get; set; } = string.Empty; // "complete", "delete", "incomplete"
}