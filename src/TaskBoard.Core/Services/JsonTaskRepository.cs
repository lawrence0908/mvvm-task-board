using System.Text.Json;
using TaskBoard.Core.Models;

namespace TaskBoard.Core.Services;

/// <summary>
/// Stores tasks as a JSON file on disk.
/// </summary>
/// <remarks>
/// The file path is passed in, so the composition root decides where the file lives
/// and tests can use a temporary path.
/// </remarks>
/// <remarks>
/// Initializes a new instance of the <see cref="JsonTaskRepository"/> class.
/// </remarks>
/// <param name="filePath">The full path of the JSON file to read and write.</param>
public class JsonTaskRepository(string filePath) : ITaskRepository
{
    /// <summary>
    /// The serializer settings, shared by every call. The JSON is indented so it is easy to read.
    /// </summary>
    /// <remarks>
    /// Indent the JSON so people can read the file.
    /// </remarks>
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    /// <summary>
    /// The full path of the JSON file.
    /// </summary>
    /// <remarks>
    /// Set once in the constructor and never changed.
    /// </remarks>
    private readonly string _filePath = filePath;

    /// <summary>
    /// Reads the tasks from the JSON file.
    /// </summary>
    /// <returns>The saved tasks, or an empty list when the file does not exist or contains the JSON value null.</returns>
    /// <exception cref="JsonException">The file is empty or does not contain valid JSON.</exception>
    public IReadOnlyList<TaskItem> Load()
    {
        // Return an empty list when nothing has been saved yet.
        if (!File.Exists(_filePath))
        {
            return [];
        }

        // Read the whole file as text.
        var json = File.ReadAllText(_filePath);

        // Convert the text to tasks; fall back to an empty list when the file holds "null".
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? [];
    }

    /// <summary>
    /// Writes the tasks to the JSON file, creating the folder first when it is missing.
    /// </summary>
    /// <param name="tasks">The complete list of tasks to store.</param>
    public void Save(IEnumerable<TaskItem> tasks)
    {
        // Find the folder that will hold the file.
        var folder = Path.GetDirectoryName(_filePath);

        // Create the folder when it does not exist yet.
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        // Convert the tasks to indented JSON and replace the file contents.
        File.WriteAllText(_filePath, JsonSerializer.Serialize(tasks, Options));
    }
}
