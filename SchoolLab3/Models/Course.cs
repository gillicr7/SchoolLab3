namespace SchoolLab3.Models;

public class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
    
    public bool IsActive { get; set; }
}