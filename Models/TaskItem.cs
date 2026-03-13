namespace TimeTracker;

public class TaskItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = "";
    public TimeSpan Duration { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsCompleted { get; set; } = true;
    public DateTime? LastUpdatedAt { get; set; }
}