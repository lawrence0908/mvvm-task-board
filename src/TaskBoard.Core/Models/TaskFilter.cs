namespace TaskBoard.Core.Models;

/// <summary>
/// Chooses which tasks the task list shows.
/// </summary>
public enum TaskFilter
{
    /// <summary>
    /// Show every task, done or not.
    /// </summary>
    All,

    /// <summary>
    /// Show only tasks that are not done yet.
    /// </summary>
    Active,

    /// <summary>
    /// Show only tasks that are done.
    /// </summary>
    Done
}
