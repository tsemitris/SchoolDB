using System;
using System.Collections.Generic;

namespace ConsoleApp.Models;

public partial class Grade
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public int TeacherId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public int GradeValueId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual GradeValue GradeValue { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual Employee Teacher { get; set; } = null!;
}
