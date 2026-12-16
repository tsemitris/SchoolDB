using ConsoleApp.Services;
using ConsoleApp.Views;

namespace ConsoleApp.Controllers
{
    internal class StudentController
    {
        private readonly StudentView _studentView;
        private readonly StudentService _studentService;

        public  StudentController()
        {
            _studentView = new StudentView();
            _studentService = new StudentService();
        }

        public void Run()
        {

            while (true)
            {
                string userChoice = _studentView.ShowMenu();

                switch (userChoice)
                {
                    case "All students":

                        _studentView.OrderByMenu();

                        break;
                    case "Add student":
                        break;
                    default:
                        return;
                }
            }
        }


    }
}
