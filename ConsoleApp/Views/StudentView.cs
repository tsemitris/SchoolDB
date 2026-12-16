using ConsoleApp.Views.Shared;
using Spectre.Console;

namespace ConsoleApp.Views
{
    internal class StudentView
    {
        public string ShowMenu()
        {
            return MenuView.ShowMenu("Admin portal", ["All students", "Add student", "Go back"]);
        }

        public string ShowSortByMenu()
        {
            return MenuView.ShowMenu("Admin portal \n[grey]How do you want to sort the students?[/]", ["Surname", "Last name", "Go back"]);
        }
    }
}
