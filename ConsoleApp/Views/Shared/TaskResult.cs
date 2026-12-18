using Spectre.Console;

namespace ConsoleApp.Views.Shared
{
    internal class TaskResult
    {
        public static void ShowTaskResult(bool success, string directionName)
        {
            Console.Clear();

            var panel = new Panel(
            success
                ? $"[green bold]{directionName} added successfully![/]"
                : $"[red bold]Failed to add {directionName}.[/]")
            {
                Border = BoxBorder.Rounded
            }
            .BorderColor(success ? Color.Green : Color.Red)
            .Padding(2, 1);

            AnsiConsole.Write(panel);
            Console.ReadKey(false);
            Thread.Sleep(5 * 1000);
        }
    }
}
