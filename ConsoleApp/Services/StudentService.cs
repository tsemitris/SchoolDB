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

        public List<Student> GetStudentByClassId(int classId)
        {
            using SchoolDBContext context = new SchoolDBContext();

            return context.Students.Where(s => s.ClassId == classId).ToList();
        }

        public List<Student> GetStundetsSortedBy(Func<Student, object> orderBy, bool descending = false)
        {
            using SchoolDBContext context = new SchoolDBContext();

            return descending
                ? context.Students.OrderByDescending(orderBy).ToList()
                : context.Students.OrderBy(orderBy).ToList();
        }

        public List<Class> GetClasses()
        {
            using SchoolDBContext context = new SchoolDBContext();

            return context.Classes.ToList();
        }

        public bool AddStudent(Student newStudent)
        {
            using SchoolDBContext context = new SchoolDBContext();

            context.Students.Add(newStudent);
            return context.SaveChanges() > 0;
        }
    }
}