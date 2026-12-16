using ConsoleApp.Data;
using ConsoleApp.Models;

namespace ConsoleApp.Services
{
    internal class StudentService
    {
        public List<Student> GetStudents()
        {
            using SchoolDBContext context = new SchoolDBContext();
            
            return context.Students.ToList();
    }
}

        public List<Class> GetClasses()
        {
            SchoolDBContext context = new SchoolDBContext();

            return context.Classes.ToList();
        }
    }
}