using TaskBoard.Core.Models;

namespace TaskBoard.Core.Services;

/// <summary>
/// The storage contract for tasks.
/// </summary>
/// <remarks>
/// View models depend on this interface and never on a file, so tests can use a fake
/// and the storage can change later.
/// </remarks>
public interface ITaskRepository
{
    /// <summary>
    /// Loads all saved tasks.
    /// </summary>
    /// <returns>The saved tasks, or an empty list when nothing has been saved yet.</returns>
    IReadOnlyList<TaskItem> Load();

    /// <summary>
    /// Saves the given tasks, replacing whatever was saved before.
    /// </summary>
    /// <param name="tasks">The complete list of tasks to store.</param>
    void Save(IEnumerable<TaskItem> tasks);
}
