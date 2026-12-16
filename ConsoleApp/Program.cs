using ConsoleApp.Controllers;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MainController mainController = new MainController();

            mainController.Run();
        }
    }
}
