using ConsoleApp.Views;

namespace ConsoleApp.Controllers
{
    internal class MainController
    {
        private readonly MainView _mainView;
        private readonly StudentController _studentController;
        private readonly EmployeeController _employeeController;

        public MainController()
        {
            _mainView = new MainView();
            _studentController = new StudentController();
            _employeeController = new EmployeeController();
        }

        public void Run()
        {

            while (true)
            {
                string mainMenuUserChoice = _mainView.ShowMenu();

                switch (mainMenuUserChoice)
                {
                    case "Students":

                        _studentController.Run();

                        break;
                    case "Employees":

                        _employeeController.Run();
                        break;
                    default:
                        return;
                }
            }
        }
    }
}
