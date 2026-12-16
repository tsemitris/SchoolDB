using Spectre.Console;

namespace ConsoleApp.Views
{
    internal class MainView
    {
        public string DisplayMainMenu()
        {
            return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Admin portal")
                //.HighlightStyle(new Style(Color.White, Decoration.Bold))
                .HighlightStyle(new Style(Color.White, Color.Black, Decoration.Bold))
                .UseConverter(choice => choice switch
                {
                    "Students" => "[grey]Students[/]",
                    "Employees" => "[grey]Employees[/]",
                    "Exit" => "[Red]Exit[/]",
                    _ => choice
                })
                .AddChoices("Students", "Employees", "Exit"));
        }
    }
}
