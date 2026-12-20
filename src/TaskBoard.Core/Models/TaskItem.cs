namespace TaskBoard.Core.Models;

// Plain data for one task. No UI logic here, so it can be saved to JSON as-is.
public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public DateTime CreatedAt { get; set; }
}
