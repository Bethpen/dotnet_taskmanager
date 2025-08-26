using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.DTOs;

public class CreateTaskDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
        
    [StringLength(1000)]
    public string? Description { get; set; }
        
    [StringLength(50)]
    public string? Category { get; set; }
        
    public DateTime? DueDate { get; set; }
}