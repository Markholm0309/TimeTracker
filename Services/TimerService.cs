using Spectre.Console;
using TimeTracker.Storage;

namespace TimeTracker.Services;

public class TimerService(TaskStore store)
{
    private readonly object _saveLock = new();

    public void Run(List<TaskItem> tasks, TaskItem task, bool resumeFromExistingDuration)
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine($"[green]Opgave:[/] [bold]{task.Title}[/]");
        AnsiConsole.MarkupLine("[grey]SPACE = pause/unpause, ENTER = stop & gem[/]");

        var totalElapsed = resumeFromExistingDuration ? task.Duration : TimeSpan.Zero;

        var running = true;
        var paused = false;
        DateTime? activeStart = DateTime.Now;

        task.IsCompleted = false;
        task.LastUpdatedAt = DateTime.Now;

        lock (_saveLock)
        {
            store.Save(tasks);
        }

        using var cts = new CancellationTokenSource();
        var token = cts.Token;

        var autosave = Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), token);

                    var snapshotElapsed = totalElapsed;
                    if (!paused && activeStart is not null)
                        snapshotElapsed += (DateTime.Now - activeStart.Value);

                    lock (_saveLock)
                    {
                        task.Duration = snapshotElapsed;
                        task.LastUpdatedAt = DateTime.Now;
                        store.Save(tasks);
                    }
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }, token);

        var ui = Task.Run(async () =>
        {
            while (running)
            {
                var displayElapsed = totalElapsed;

                if (!paused && activeStart is not null)
                    displayElapsed += (DateTime.Now - activeStart.Value);

                var status = paused ? "[red]PAUSE[/]" : "[green]KØRER[/]";

                AnsiConsole.Markup(
                    $"\rTid: [yellow]{displayElapsed:hh\\:mm\\:ss}[/]  Status: {status}     ");

                await Task.Delay(250, token);
            }
        });

        while (running)
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(50);
                continue;
            }

            var key = Console.ReadKey(intercept: true);

            switch (key.Key)
            {
                case ConsoleKey.Spacebar when !paused:
                {
                    if (activeStart is not null)
                        totalElapsed += (DateTime.Now - activeStart.Value);

                    paused = true;
                    activeStart = null;
                    break;
                }

                case ConsoleKey.Spacebar:
                    paused = false;
                    activeStart = DateTime.Now;
                    break;

                case ConsoleKey.Enter:
                {
                    if (!paused && activeStart is not null)
                        totalElapsed += (DateTime.Now - activeStart.Value);

                    running = false;
                    break;
                }
            }
        }

        cts.Cancel();

        lock (_saveLock)
        {
            task.Duration = totalElapsed;
            task.IsCompleted = true;
            task.LastUpdatedAt = DateTime.Now;
            store.Save(tasks);
        }

        AnsiConsole.Clear();
    }
}