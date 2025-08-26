namespace TaskManagerApi.DTOs;

public class TaskResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Completed { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public DateTime? DueDate { get; set; }
    public int Order { get; set; }
    public bool IsOverdue => DueDate.HasValue && DueDate < DateTime.UtcNow && !Completed;

}