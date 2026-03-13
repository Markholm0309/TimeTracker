using System.Text.Json;

namespace TimeTracker.Storage;

public class TaskStore
{
    public TaskStore()
    {
        var folder = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TimeTracker");

        Directory.CreateDirectory(folder);
        Path = System.IO.Path.Combine(folder, "tasks.json");
    }

    private string Path { get; }
    public List<TaskItem> Load()
    {
        if (!File.Exists(Path))
            return [];

        var json = File.ReadAllText(Path);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? [];
    }

    public void Save(List<TaskItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(Path, json);
    }
}