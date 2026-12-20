namespace SchoolLab3.Models;

public class Grade
{
    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public int TeacherId { get; set; }

    public int PossibleGradeId { get; set; }

    public DateOnly GradeDate { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual CourseRegistration CourseRegistration { get; set; } = null!;

    public virtual PossibleGrade PossibleGrade { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual Staff Teacher { get; set; } = null!;
}