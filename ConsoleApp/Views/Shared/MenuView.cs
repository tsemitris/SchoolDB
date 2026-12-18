using Microsoft.Extensions.Primitives;
using Spectre.Console;

namespace ConsoleApp.Views.Shared
{
    internal class MenuView
    {
        public static string ShowMenu(string title, List<String> choices)
        {
            return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title(title)
                .HighlightStyle(new Style(Color.White, Color.Black, Decoration.Bold))
                .UseConverter(choice => choice switch
                {
                    "Go back" or "Exit" or "None" => $"[Red]{choice}[/]",
                    _ => $"[grey]{choice}[/]"
                })
                .AddChoices(choices));
        }
    }
}
