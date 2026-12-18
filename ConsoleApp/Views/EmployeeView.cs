using ConsoleApp.Models;
using ConsoleApp.Views.Shared;
using Spectre.Console;
using System.Globalization;

namespace ConsoleApp.Views
{
    internal class EmployeeView
    {
        public string ShowMenu()
        {
            return MenuView.ShowMenu("Admin portal", ["Add employee", "All employees", "Employees by role", "Go back"]);
        }

        public string ShowEmployeesByRoleMenu(List<String> choices)
        {
            return MenuView.ShowMenu("[grey]Choose a position:[/]", choices);
        }


        public void ShowEmployeeTable(List<Employee> employees, List<Position> position)
        {
            var table = new Table()
                .Title("Employees");

            table.AddColumn("Position");
            table.AddColumn("Surname");
            table.AddColumn("Last name");
            table.AddColumn("Phone number");
            table.AddColumn("Email");
            table.AddColumn("Employment date");
            table.AddColumn("Status");

            foreach (Employee employee in employees)
            {
                string employeePosition = position.FirstOrDefault(p => p.Id == employee.PositionId)?.Name ?? "Unassign";

                table.AddRow(
                    $"{employeePosition}",
                    $"{employee.FirstName}",
                    $"{employee.LastName}",
                    $"{employee.PhoneNumber}",
                    $"{employee.Email}",
                    $"{employee.EmploymentDate}",
                    $"{(employee.IsActive == true ? "[Green bold]Active[/]" : "[Red]Inactive[/]")}"
                );
            }

            AnsiConsole.Write(table);


            AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
            Console.ReadKey(true);
        }

        public Employee ShowNewEmployeeForm()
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

            string employmentDate = AnsiConsole.Prompt(
            new TextPrompt<string>("[white bold]Employement date:[/]")
                .DefaultValue($"{DateTime.Now:yyyy-MM-dd}")
                .Validate(input =>
                    DateTime.TryParseExact(input, "yyyy-MM-dd", null, DateTimeStyles.None, out _)
                        ? ValidationResult.Success()
                        : ValidationResult.Error("[red]Invalid date.[/] [grey]\nEnter a valid date (yyyy-MM-dd).[/]")
                    )
                );


            return new Employee
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phoneNumber,
                EmploymentDate = DateOnly.ParseExact(employmentDate, "yyyy-MM-dd", CultureInfo.InvariantCulture)
            };
        }
    }
}
