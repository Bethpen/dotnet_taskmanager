namespace TaskManagerApi.DTOs;

public class TaskQueryParams
{
    public string? Status { get; set; } // "all", "pending", "completed"
    public string? Search { get; set; }
    public string? SortBy { get; set; } = "newest"; // "newest", "oldest", "alphabetical", "dueDate"
    public string? Category { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}