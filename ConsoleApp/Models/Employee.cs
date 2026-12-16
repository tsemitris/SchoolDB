using System;
using System.Collections.Generic;

namespace ConsoleApp.Models;

public partial class Employee
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public DateOnly EmploymentDate { get; set; }

    public bool? IsActive { get; set; }

    public int PositionId { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual Position Position { get; set; } = null!;
}
