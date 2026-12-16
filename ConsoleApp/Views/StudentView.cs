using ConsoleApp.Models;
using ConsoleApp.Views.Shared;
using Spectre.Console;

namespace ConsoleApp.Views
{
    internal class StudentView
    {
        public string ShowMenu()
        {
            return MenuView.ShowMenu("Admin portal", ["Add student", "All students", "Class students", "Go back"]);
        }

        public string ShowSortByMenu()
        {
            return MenuView.ShowMenu("Admin portal \n[grey]How do you want to sort the students?[/]", ["Surname", "Last name", "Go back"]);
        }

        public string ShowSortDirectionMenu()
        {
            return MenuView.ShowMenu("Admin portal \n[grey]How do you want to sort the students?[/]", ["Ascending (A-Ö)", "Descending (Ö-A)",  "Go back"]);
        }

        public string ShowClassesMenu(List<String> choices)
        {
            return MenuView.ShowMenu("Admin portal \n[grey]Choose a class to view its students.[/]", choices);
        }

        public void ShowStudentTable(List<Student> students, List<Class> classes)
        {
            var studentTable = new Table()
                .Title("Students");

            studentTable.AddColumn("Class");
            studentTable.AddColumn("Surname");
            studentTable.AddColumn("Last name");
            studentTable.AddColumn("Personal number");
            studentTable.AddColumn("Phone number");
            studentTable.AddColumn("Email");
            studentTable.AddColumn("Adress");
            studentTable.AddColumn("Enrollment date");
            studentTable.AddColumn("Status");

            foreach (Student student in students)
            {
                string studentClass = classes.FirstOrDefault(c => c.Id == student.ClassId)?.Name ?? "Unassign";

                studentTable.AddRow(
                    $"{studentClass}",
                    $"{student.FirstName}",
                    $"{student.LastName}",
                    $"{student.PersonalNumber}",
                    $"{student.PhoneNumber}",
                    $"{student.Email}",
                    $"{student.Address}",
                    $"{student.EnrollmentDate}",
                    $"{(student.IsActive == true ? "[Green bold]Active[/]" : "[Red]Inactive[/]")}"
                );
            }

            AnsiConsole.Write(studentTable);


            AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
            Console.ReadKey(true);
        }
    }
}
