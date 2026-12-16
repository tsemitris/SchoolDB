using ConsoleApp.Views;

namespace ConsoleApp.Controllers
{
    internal class MainController
    {
        private readonly MainView _mainView;

        public MainController()
        {
            _mainView = new MainView();
        }

        public void Run()
        {
            string mainMenuUserChoice = _mainView.DisplayMainMenu();

            while (true)
            {
                switch (mainMenuUserChoice)
                {
                    case "Students":
                        break;
                    case "Employees":
                        break;
                    default:
                        return;
                }
            }
        }
    }
}
