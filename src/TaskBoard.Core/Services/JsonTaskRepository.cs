using System.Text.Json;
using TaskBoard.Core.Models;

namespace TaskBoard.Core.Services;

// Stores tasks as a JSON file. The path is passed in so the composition root
// decides where the file lives and tests can use a temp path.
public class JsonTaskRepository : ITaskRepository
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _filePath;

    public JsonTaskRepository(string filePath)
    {
        _filePath = filePath;
    }

    public IReadOnlyList<TaskItem> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<TaskItem>();
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }

    public void Save(IEnumerable<TaskItem> tasks)
    {
        var folder = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        File.WriteAllText(_filePath, JsonSerializer.Serialize(tasks, Options));
    }
}
