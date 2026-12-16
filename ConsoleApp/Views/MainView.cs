using ConsoleApp.Views.Shared;

namespace ConsoleApp.Views
{
    internal class MainView
    {
        public string ShowMenu()
        {
            return MenuView.ShowMenu("Admin portal", ["Students", "Employees", "Exit"]);
        }
    }
}
