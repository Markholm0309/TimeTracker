using Spectre.Console;

namespace TimeTracker.UI;

public enum TaskAction
{
    Restart,
    Reset,
    Rename,
    Delete,
    Back
}

public class TaskListView
{
    private sealed record TaskChoice(TaskItem Task)
    {
        public override string ToString()
        {
            // var status = Task.IsCompleted ? "[grey]Afsluttet[/]" : "[green]Kører[/]";
            var dur = Task.Duration.ToString(@"hh\:mm\:ss");
            var createdAt = Task.CreatedAt.ToString("dd/MM");
            return $"[green]{Task.Title}[/] [yellow]{dur}[/] [purple]{createdAt}[/]";
        }
    }

    public static TaskItem? SelectTask(List<TaskItem> tasks)
    {
        AnsiConsole.Clear();
        var ordered = tasks
            .OrderByDescending(t => t.LastUpdatedAt ?? t.CreatedAt)
            .ToList();

        var choices = ordered.Select(t => new TaskChoice(t)).ToList();
        const string separator = "------------------------";
        const string back = "Tilbage";

        while (true)
        {
            var prompt = new SelectionPrompt<string>()
                .Title("Vælg en opgave:")
                .PageSize(12)
                .MoreChoicesText("[grey](Brug piltaster til at scrolle)[/]");

            prompt.AddChoices(choices.Select(c => c.ToString()));
            prompt.AddChoice($"[grey]{separator}[/]");
            prompt.AddChoice($"[yellow]{back}[/]");

            var selected = AnsiConsole.Prompt(prompt);
            if (selected.Contains(separator))
                continue;

            if (selected.Contains(back))
                return null;

            var match = choices.FirstOrDefault(c => c.ToString() == selected);
            if (match is null)
                continue;

            return match.Task;
        }
    }

    public static TaskAction SelectAction(TaskItem task)
    {
        AnsiConsole.Clear();
        var action = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"Handling for: [bold]{task.Title}[/]")
                .AddChoices(
                    "Genoptag",
                    "Nulstil tid",
                    "Omdøb",
                    "Slet",
                    "Tilbage"));

        return action switch
        {
            "Genoptag" => TaskAction.Restart,
            "Nulstil tid" => TaskAction.Reset,
            "Omdøb" => TaskAction.Rename,
            "Slet" => TaskAction.Delete,
            _ => TaskAction.Back
        };
    }
}