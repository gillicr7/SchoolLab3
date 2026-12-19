namespace SchoolLab3.Models;

public class PossibleGrade
{
    public int PossibleGradeId { get; set; }

    public string GradeLetter { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}