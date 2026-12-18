using ConsoleApp.Models;
using ConsoleApp.Services;
using ConsoleApp.Views;
using ConsoleApp.Views.Shared;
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

                List<Class> classesList = new();

                AnsiConsole.Status()
                    .Start("Loading students...", ctx =>
                    {
                        classesList = _studentService.GetClasses();
                    });

                List<String> classesName = classesList.Select(c => c.Name).ToList();


                string userChoice = _studentView.ShowMenu();
                switch (userChoice)
                {
                    case "Add student":
                        Student newStudent = _studentView.ShowNewStudentForm();

                        // Add none option in the menu
                        classesName.Add("None");
                        // Display all the classes
                        string classUserInput = _studentView.ShowClassesMenu(classesName); 

                        // Get the class that user picked and add it to the array
                        newStudent.ClassId = classesList.FirstOrDefault(c => c.Name == classUserInput)?.Id;

                        // Add the user to db and return if the operation was success or not
                        bool success = _studentService.AddStudent(newStudent);

                        TaskResult.ShowTaskResult(success, "Student");

                        break;
                    case "All students":
                        string orderByUserInput = _studentView.ShowSortByMenu();

                        switch (orderByUserInput)
                        {
                            case "Surname":
                                OrderByChoice(s => s.FirstName, classesList);

                                break;
                            case "Last name":
                                OrderByChoice(s => s.LastName, classesList);

                                break;
                            default:
                                break;
                        }

                        break;
                    case "Class students":
                        classesName.Add("Go back");
                        StudentsInClass(classesName, classesList);

                        break;
                    default:
                        return;
                }
            }
        }

        private void OrderByChoice(Func<Student, object> orderBy, List<Class> classes)
        {
            string sortingDirectionUserInput = _studentView.ShowSortDirectionMenu();
            List<Student> studentsList;


            switch (sortingDirectionUserInput)
            {
                case "Descending (Ö-A)":
                    studentsList = _studentService.GetStundetsSortedBy(orderBy, true);

                    _studentView.ShowStudentTable(studentsList, classes);
                    break;

                case "Ascending (A-Ö)":
                    studentsList = _studentService.GetStundetsSortedBy(orderBy);

                    _studentView.ShowStudentTable(studentsList, classes);
                    break;
                default:
                    break;
            }

        }

        private void StudentsInClass(List<String> choices, List<Class> classes)
        {
            AnsiConsole.MarkupLine("Admin portal");
            string classUserInput = _studentView.ShowClassesMenu(choices);

            switch (classUserInput)
            {
                case "Go back":
                    break;
                default:
                    Class? schoolClass = classes.FirstOrDefault(c => c.Name == classUserInput);
                    if (schoolClass == null) break;

                    List<Student> students = _studentService.GetStudentByClassId(schoolClass.Id);
                    _studentView.ShowStudentTable(students, classes);

                    break;
            }
        }
    }
}
