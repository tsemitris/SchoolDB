using System;
using System.Collections.Generic;

namespace ConsoleApp.Models;

public partial class GradeValue
{
    public int Id { get; set; }

    public string Value { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
