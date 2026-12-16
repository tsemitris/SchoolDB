using ConsoleApp.Models;
using ConsoleApp.Services;
using ConsoleApp.Views;
using Spectre.Console;

namespace ConsoleApp.Controllers
{
    internal class StudentController
    {
        private readonly StudentView _studentView;
        private readonly StudentService _studentService;

        public StudentController()
        {
            _studentView = new StudentView();
            _studentService = new StudentService();
        }

        public void Run()
        {

            while (true)
            {
                AnsiConsole.Clear();
                string userChoice = _studentView.ShowMenu();

                switch (userChoice)
                {
                    case "Add student":
                        break;
                    case "All students":

                        string orderByUserInput = _studentView.ShowSortByMenu();

                        switch (orderByUserInput)
                        {
                            case "Surname":
                                OrderByChoice(s => s.FirstName);

                                break;
                            case "Last name":
                                OrderByChoice(s => s.LastName);

                                break;
                            default:
                                break;
                        }

                        break;
                    case "Class students":
                        List<Class> classes = _studentService.GetClasses();
                        List<String> choices = []; 

                        foreach(Class schoolClass in classes)
                        {
                            choices.Add(schoolClass.Name); 
                        }

                        choices.Add("Go back");
                        StudentsInClass(choices);

                        break;
                    default:
                        return;
                }
            }
        }

        private void OrderByChoice(Func<Student, object> orderBy)
        {
            string sortingDirectionUserInput = _studentView.ShowSortDirectionMenu();
            List<Student> studentsList;
            List<Class> classes;


            switch (sortingDirectionUserInput)
            {
                case "Descending (Ö-A)":
                    classes = _studentService.GetClasses();
                    studentsList = _studentService.GetStundetsSortedBy(orderBy, true);

                    _studentView.ShowStudentTable(studentsList, classes);
                    break;

                case "Ascending (A-Ö)":
                    classes = _studentService.GetClasses();
                    studentsList = _studentService.GetStundetsSortedBy(orderBy);

                    _studentView.ShowStudentTable(studentsList, classes);
                    break;
                default:
                    break;
            }

        }

        private void StudentsInClass(List<String> choices)
        {
            string classUserInput = _studentView.ShowClassesMenu(choices);

            switch(classUserInput)
            {
                case "Go Back":
                    break;
                default:
                    List<Class> classes = _studentService.GetClasses();
                    int schoolClass = classes.FirstOrDefault(c => c.Name == classUserInput)?.Id ?? 0;
                    if (schoolClass == 0) break;

                    List<Student> students = _studentService.GetStudentByClassId(schoolClass);
                    _studentView.ShowStudentTable(students, classes);

                    break;
            }
        }
    }
}
