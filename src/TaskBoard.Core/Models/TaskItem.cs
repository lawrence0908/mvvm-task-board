namespace TaskBoard.Core.Models;

/// <summary>
/// Plain data for one task.
/// </summary>
/// <remarks>
/// It holds no UI logic, so it can be saved to and loaded from JSON as it is.
/// </remarks>
public class TaskItem
{
    /// <summary>
    /// Gets or sets the unique identifier of the task.
    /// </summary>
    /// <remarks>
    /// Create a new Guid for every task.
    /// </remarks>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the short title shown in the task list.
    /// </summary>
    /// <remarks>
    /// Start empty; the user types the title.
    /// </remarks>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the longer text shown in the detail panel.
    /// </summary>
    /// <remarks>
    /// Start empty; the user fills it in the detail panel.
    /// </remarks>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the task is done.
    /// </summary>
    /// <remarks>
    /// Start as false; set to true when the user marks the task done.
    /// </remarks>
    public bool IsDone { get; set; }

    /// <summary>
    /// Gets or sets the date and time the task was created.
    /// </summary>
    /// <remarks>
    /// Set by the caller, using IClock, when the task is created.
    /// </remarks>
    public DateTime CreatedAt { get; set; }
}
