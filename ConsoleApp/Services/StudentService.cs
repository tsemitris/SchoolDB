using System;
using System.Collections.Generic;
using System.Text;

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
