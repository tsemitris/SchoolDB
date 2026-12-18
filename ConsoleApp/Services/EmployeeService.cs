using ConsoleApp.Data;
using ConsoleApp.Models;

namespace ConsoleApp.Services
{
    internal class EmployeeService
    {
        public List<Employee> GetEmployees()
        {
            using SchoolDBContext context = new SchoolDBContext();
            return context.Employees.OrderBy(p => p.FirstName).ToList();
        }

        public List<Employee> GetEmployeesByPositionID(int positionId)
        {
            using SchoolDBContext context = new SchoolDBContext();
            return context.Employees.Where(e => e.PositionId == positionId).ToList();
        }

        public List<Position> GetEmploymentPositions()
        {
            using SchoolDBContext context = new SchoolDBContext();
            return context.Positions.ToList();
        }

        public bool AddEmployee(Employee newEmployee)
        {
            using SchoolDBContext context = new SchoolDBContext();

            context.Employees.Add(newEmployee);
            return context.SaveChanges() > 0;
        }
    }
}
