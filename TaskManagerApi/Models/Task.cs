using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Models;

public class Task
{
    public int Id { get; set; }

    [Required] [StringLength(200)] public string Title { get; set; } = string.Empty;

    public bool Completed { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [StringLength(1000)] public string? Description { get; set; }

    [StringLength(50)] public string? Category { get; set; }

    public DateTime? DueDate { get; set; }

    public int Order { get; set; }
}
