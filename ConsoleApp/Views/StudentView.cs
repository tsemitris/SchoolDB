using ConsoleApp.Models;
using ConsoleApp.Views.Shared;
using Spectre.Console;
using System.Globalization;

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
            return MenuView.ShowMenu("Admin portal \n[grey]How do you want to sort the students?[/]", ["Ascending (A-Ö)", "Descending (Ö-A)", "Go back"]);
        }

        public string ShowClassesMenu(List<String> choices)
        {
            return MenuView.ShowMenu("[grey]Choose a class:[/]", choices);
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

        public Student ShowNewStudentForm()
        {
            string firstName = AnsiConsole.Prompt(new TextPrompt<string>("[white bold]First name:[/]")
                .Validate(input =>
                   input.All(char.IsLetter)
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[Red]Only letters are allowed! Try again..[/]")));

            string lastName = AnsiConsole.Prompt(new TextPrompt<string>("[white bold]Last name:[/]")
                .Validate(input =>
                    input.All(char.IsLetter)
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[Red]Only letters are allowed! Try again..[/]")));

            string email = AnsiConsole.Prompt(new TextPrompt<string>("[white bold]Email:[/]")
                .Validate(input =>
                    input.Contains("@") && input.Contains(".")
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Invalid email address.[/] [grey]\nPlease enter a valid email address (e.g. name@example.com).[/]")));

            string phoneNumber = AnsiConsole.Prompt(new TextPrompt<string>("[white bold]Phone number:[/]")
                .Validate(input =>
                    input.All(char.IsDigit) && input.Length == 10 && input.StartsWith("07")
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Invalid phone number.[/] [grey]\nEnter a valid Swedish mobile number (10 digits starting with 07).[/]")));

            string personalNumber = AnsiConsole.Prompt(new TextPrompt<string>("[white bold]Personal number:[/]")
                .Validate(input =>
                    input.All(char.IsDigit) && input.Length == 12
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Invalid personal number.[/] [grey]\nEnter exactly 12 digits (YYYYMMDDXXXX).[/]")));

            string adress = AnsiConsole.Prompt(new TextPrompt<string>("[white bold]Adress:[/]")
                .Validate(input =>
                    input.Length > 5
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Invalid address.[/] [grey]\nPlease enter a valid address.[/]")));

            string enrollmentDate = AnsiConsole.Prompt(
            new TextPrompt<string>("[white bold]Enrollment date:[/]")
                .DefaultValue($"{DateTime.Now:yyyy-MM-dd}")
                .Validate(input =>
                    DateTime.TryParseExact(input, "yyyy-MM-dd", null, DateTimeStyles.None, out _)
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Invalid date.[/] [grey]\nEnter a valid date (yyyy-MM-dd).[/]")
                    )
                );

            return new Student
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phoneNumber,
                PersonalNumber = personalNumber,
                Address = adress,
                EnrollmentDate = DateOnly.ParseExact(enrollmentDate, "yyyy-MM-dd", CultureInfo.InvariantCulture)
            };
        }

        public void ShowTaskResult(bool success, string directionName)
        {
            Console.Clear();

            var panel = new Panel(
            success
                ? $"[green bold]{directionName} added successfully![/]"
                : $"[red bold]Failed to add {directionName}.[/]")
                {
                    Border = BoxBorder.Rounded
                }
            .BorderColor(success ? Color.Green : Color.Red)
            .Padding(2,1);

            AnsiConsole.Write(panel);
            Thread.Sleep(5 * 1000);
        }
    }
}
