using Spectre.Console;
using TimeTracker.Services;
using TimeTracker.Storage;

namespace TimeTracker.UI;

public class Menu
{
    private readonly TaskStore _store;
    private readonly TimerService _timer;
    private readonly TaskListView _listView;
    private readonly List<TaskItem> _tasks;

    public Menu(TaskStore store, TimerService timer)
    {
        _store = store;
        _timer = timer;
        _listView = new TaskListView();
        _tasks = _store.Load();
    }

    public void Run()
    {
        while (true)
        {
            AnsiConsole.Clear();

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[bold]Time Tracker[/]")
                    .AddChoices(
                        "[green]Opret ny[/]",
                        "[cyan]Vis opgaver[/]",
                        "[red]Afslut[/]"
                    ));

            switch (choice)
            {
                case "[green]Opret ny[/]":
                    CreateTask();
                    break;

                case "[cyan]Vis opgaver[/]":
                    ShowTasks();
                    break;

                case "[red]Afslut[/]":
                    return;
            }
        }
    }

    private void CreateTask()
    {
        var title = AnsiConsole.Ask<string>("Titel:");
        var task = new TaskItem
        {
            Title = title,
            Duration = TimeSpan.Zero,
            CreatedAt = DateTime.Now,
            IsCompleted = false,
            LastUpdatedAt = DateTime.Now
        };

        _tasks.Add(task);
        _store.Save(_tasks);
        _timer.Run(_tasks, task, resumeFromExistingDuration: false);
    }

    private void ShowTasks()
    {
        if (_tasks.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]Ingen opgaver endnu.[/]");
            Console.ReadKey(intercept: true);
            return;
        }

        while (true)
        {
            var task = TaskListView.SelectTask(_tasks);
            if (task is null)
                return;
            
            var action = TaskListView.SelectAction(task);
            if (action == TaskAction.Back) continue;

            switch (action)
            {
                case TaskAction.Restart:
                    _timer.Run(_tasks, task, resumeFromExistingDuration: true);
                    break;

                case TaskAction.Reset:
                    task.Duration = TimeSpan.Zero;
                    task.IsCompleted = true;
                    task.LastUpdatedAt = DateTime.Now;
                    _store.Save(_tasks);
                    break;

                case TaskAction.Rename:
                {
                    var newTitle = AnsiConsole.Ask<string>($"Ny title:");
                    task.Title = newTitle;
                    task.LastUpdatedAt = DateTime.Now;
                    _store.Save(_tasks);
                    break;
                }

                case TaskAction.Delete:
                {
                    var ok = AnsiConsole.Confirm("Er du sikker på at du vil slette opgaven?");
                    if (ok)
                    {
                        _tasks.Remove(task);
                        _store.Save(_tasks);
                    }
                    break;
                }
            }
        }
    }
}