namespace SchoolLab3.Models;

public class Class
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public int ResponsibleTeacherId { get; set; }

    public virtual Staff ResponsibleTeacher { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}