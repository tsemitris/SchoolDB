using ConsoleApp.Models;
using ConsoleApp.Services;
using ConsoleApp.Views;
using ConsoleApp.Views.Shared;
using Spectre.Console;

namespace ConsoleApp.Controllers
{
    internal class EmployeeController
    {
        private readonly EmployeeView _employeeView;
        private readonly EmployeeService _employeeService;

        public EmployeeController()
        {
            _employeeView = new EmployeeView();
            _employeeService = new EmployeeService();
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();

                List<Employee> employeesList = new();
                List<Position> positionsList = new();

                AnsiConsole.Status()
                    .Start("Loading employees...", ctx =>
                    {
                        employeesList = _employeeService.GetEmployees();
                        positionsList = _employeeService.GetEmploymentPositions();
                    });

                List<String> positionName = positionsList.Select(p => p.Name).ToList();


                string userChoice = _employeeView.ShowMenu();
                switch (userChoice)
                {
                    case "Add employee":

                        Employee newEmployee = _employeeView.ShowNewEmployeeForm();

                        // Display all employee positions
                        string employeePosition = _employeeView.ShowEmployeesByRoleMenu(positionName);

                        // Get the positions that user picked and add it to the array
                        newEmployee.PositionId = positionsList.FirstOrDefault(p => p.Name == employeePosition)!.Id;

                        // Add the user to db and return if the operation was success or not
                        bool success = _employeeService.AddEmployee(newEmployee);

                        TaskResult.ShowTaskResult(success, "Employee");
                        break;
                    case "All employees":

                        _employeeView.ShowEmployeeTable(employeesList, positionsList);
                        break;
                    case "Employees by role":

                        EmployeesByRole(positionName, positionsList);
                        break;
                    default:
                        return;
                }
            }
        }

        public void EmployeesByRole(List<String> choices, List<Position> positions)
        {
            AnsiConsole.MarkupLine("Admin portal");

            choices.Add("Go back");
            
            string positionUserInput = _employeeView.ShowEmployeesByRoleMenu(choices);
            switch (positionUserInput)
            {
                case "Go back":
                    break;
                default:
                    Position employeePosition = positions.FirstOrDefault(p => p.Name == positionUserInput)!;

                    List<Employee> employees = _employeeService.GetEmployeesByPositionID(employeePosition.Id);
                    _employeeView.ShowEmployeeTable(employees, positions);
                    break;
            }  
        }
    }
}
