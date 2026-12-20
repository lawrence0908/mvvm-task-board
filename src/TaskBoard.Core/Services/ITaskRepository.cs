using TaskBoard.Core.Models;

namespace TaskBoard.Core.Services;

// The storage contract. View models depend on this interface, never on a file,
// so tests can use a fake and the storage can change later.
public interface ITaskRepository
{
    IReadOnlyList<TaskItem> Load();
    void Save(IEnumerable<TaskItem> tasks);
}
