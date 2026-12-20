using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolLab3.Models;

var connectionString = Environment.GetEnvironmentVariable("SCHOOLLAB2_CONNECTION_STRING");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Set SCHOOLLAB2_CONNECTION_STRING before running the program.");
    return;
}

var options = new DbContextOptionsBuilder<SchoolLab2Context>()
    .UseSqlServer(connectionString)
    .Options;

while (true)
{
    Console.WriteLine("\nSchool menu");
    Console.WriteLine("1. Show all students");
    Console.WriteLine("2. Show students in a class");
    Console.WriteLine("3. Add a student");
    Console.WriteLine("4. Show staff");
    Console.WriteLine("5. Add a staff member");
    Console.WriteLine("6. Show student counts by class");
    Console.WriteLine("7. Show grades by course");
    Console.WriteLine("8. Show active courses");
    Console.WriteLine("9. Show teachers per department");
    Console.WriteLine("10. Show students, courses, and grades");
    Console.WriteLine("11. Set a grade");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    try
    {
        using var db = new SchoolLab2Context(options);

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                ShowAllStudents(db);
                break;
            case "2":
                ShowStudentsInClass(db);
                break;
            case "3":
                AddStudent(db);
                break;
            case "4":
                ShowStaff(db);
                break;
            case "5":
                AddStaff(db);
                break;
            case "6":
                ShowClassCounts(connectionString);
                break;
            case "7":
                ShowCourseGrades(connectionString);
                break;
            case "8":
                ShowActiveCourses(db);
                break;
            case "9":
                ShowTeachersPerDepartment(db);
                break;
            case "10":
                ShowStudentOverview(db);
                break;
            case "11":
                SetGrade(db);
                break;
            case "0":
            case null:
                return;
            default:
                Console.WriteLine("Choose a number from the menu.");
                break;
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("The database request failed.");
    }
    catch (DbUpdateException)
    {
        Console.WriteLine("The database could not save the new record.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine("The database request could not be started.");
    }
}

void ShowAllStudents(SchoolLab2Context db)
{
    Console.Write("Sort by 1. First name or 2. Last name: ");
    var sortBy = Console.ReadLine()?.Trim();

    Console.Write("Sort direction 1. Ascending or 2. Descending: ");
    var direction = Console.ReadLine()?.Trim();

    var students = db.Students;

    var query = (sortBy, direction) switch
    {
        ("1", "1") => students.OrderBy(student => student.FirstName),
        ("1", "2") => students.OrderByDescending(student => student.FirstName),
        ("2", "1") => students.OrderBy(student => student.LastName),
        ("2", "2") => students.OrderByDescending(student => student.LastName),
        _ => null
    };

    if (query is null)
    {
        Console.WriteLine("Enter 1 or 2 for each sorting choice.");
        return;
    }

    PrintStudents(query.ToList());
}

void ShowStudentsInClass(SchoolLab2Context db)
{
    var classId = ChooseClass(db);

    if (classId is null) return;

    var students = db.Students
        .Where(student => student.ClassId == classId.Value)
        .ToList();

    PrintStudents(students);
}

void AddStudent(SchoolLab2Context db)
{
    Console.Write("First name: ");
    var firstName = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Last name: ");
    var lastName = Console.ReadLine()?.Trim() ?? "";

    if (firstName.Length == 0 || firstName.Length > 50 ||
        lastName.Length == 0 || lastName.Length > 50)
    {
        Console.WriteLine("Each name must have 1 to 50 characters.");
        return;
    }

    var classId = ChooseClass(db);

    if (classId is null) return;

    var student = new Student
    {
        FirstName = firstName,
        LastName = lastName,
        ClassId = classId.Value
    };

    db.Students.Add(student);
    db.SaveChanges();

    Console.WriteLine("Student added.");
}

void ShowStaff(SchoolLab2Context db)
{
    IQueryable<Staff> staff = db.Staff;

    var roles = staff
        .Select(person => person.Role)
        .Distinct()
        .OrderBy(role => role)
        .ToList();

    Console.WriteLine("0. All staff");

    for (var i = 0; i < roles.Count; i++) Console.WriteLine($"{i + 1}. {roles[i]}");

    Console.Write("Choose a staff category: ");

    if (!int.TryParse(Console.ReadLine(), out var choice) ||
        choice < 0 || choice > roles.Count)
    {
        Console.WriteLine("Choose a category from the list.");
        return;
    }

    if (choice > 0)
    {
        var role = roles[choice - 1];
        staff = staff.Where(person => person.Role == role);
    }

    var people = staff
        .OrderBy(person => person.LastName)
        .ThenBy(person => person.FirstName)
        .ToList();

    if (people.Count == 0) Console.WriteLine("No staff found.");

    foreach (var person in people) Console.WriteLine($"{person.FirstName} {person.LastName} - {person.Role}");
}

void AddStaff(SchoolLab2Context db)
{
    Console.Write("First name: ");
    var firstName = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Last name: ");
    var lastName = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Role (for example Teacher): ");
    var role = Console.ReadLine()?.Trim() ?? "";

    if (firstName.Length == 0 || firstName.Length > 50 ||
        lastName.Length == 0 || lastName.Length > 50 ||
        role.Length == 0 || role.Length > 30)
    {
        Console.WriteLine("Names must have 1 to 50 characters and the role 1 to 30.");
        return;
    }

    var person = new Staff
    {
        FirstName = firstName,
        LastName = lastName,
        Role = role
    };

    db.Staff.Add(person);
    db.SaveChanges();

    Console.WriteLine("Staff member added.");
}

int? ChooseClass(SchoolLab2Context db)
{
    var classes = db.Classes
        .OrderBy(schoolClass => schoolClass.ClassName)
        .ToList();

    if (classes.Count == 0)
    {
        Console.WriteLine("There are no classes.");
        return null;
    }

    foreach (var schoolClass in classes) Console.WriteLine($"{schoolClass.ClassId}. {schoolClass.ClassName}");

    Console.Write("Enter a class ID: ");

    if (!int.TryParse(Console.ReadLine(), out var classId) ||
        !classes.Any(schoolClass => schoolClass.ClassId == classId))
    {
        Console.WriteLine("Choose a class ID from the list.");
        return null;
    }

    return classId;
}

void PrintStudents(List<Student> students)
{
    if (students.Count == 0) Console.WriteLine("No students found.");

    foreach (var student in students) Console.WriteLine($"{student.FirstName} {student.LastName}");
}

void ShowClassCounts(string connectionString)
{
    const string sql = """
                       SELECT c.ClassName,
                              CONCAT(t.FirstName, N' ', t.LastName) AS TeacherName,
                              COUNT(s.StudentID) AS StudentCount
                       FROM dbo.Class AS c
                       INNER JOIN dbo.Staff AS t ON t.StaffID = c.ResponsibleTeacherID
                       LEFT JOIN dbo.Student AS s ON s.ClassID = c.ClassID
                       GROUP BY c.ClassID, c.ClassName, t.FirstName, t.LastName
                       ORDER BY c.ClassName;
                       """;

    using var connection = new SqlConnection(connectionString);
    using var command = new SqlCommand(sql, connection);

    connection.Open();
    using var reader = command.ExecuteReader();

    while (reader.Read())
    {
        var className = reader.GetString(0);
        var teacherName = reader.GetString(1);
        var studentCount = reader.GetInt32(2);

        Console.WriteLine($"{className} - {teacherName} - {studentCount} student(s)");
    }
}

void ShowCourseGrades(string connectionString)
{
    const string sql = """
                       WITH GradePoints AS
                       (
                           SELECT g.CourseID,
                                  CASE pg.GradeLetter
                                      WHEN 'A' THEN 20.0
                                      WHEN 'B' THEN 17.5
                                      WHEN 'C' THEN 15.0
                                      WHEN 'D' THEN 12.5
                                      WHEN 'E' THEN 10.0
                                      WHEN 'F' THEN 0.0
                                  END AS Points
                           FROM dbo.Grade AS g
                           INNER JOIN dbo.PossibleGrade AS pg
                               ON pg.PossibleGradeID = g.PossibleGradeID
                       )
                       SELECT c.CourseName,
                              AVG(gp.Points) AS AveragePoints,
                              MAX(gp.Points) AS HighestPoints,
                              MIN(gp.Points) AS LowestPoints
                       FROM dbo.Course AS c
                       LEFT JOIN GradePoints AS gp ON gp.CourseID = c.CourseID
                       GROUP BY c.CourseID, c.CourseName
                       ORDER BY c.CourseName;
                       """;

    using var connection = new SqlConnection(connectionString);
    using var command = new SqlCommand(sql, connection);

    connection.Open();
    using var reader = command.ExecuteReader();

    while (reader.Read())
    {
        var courseName = reader.GetString(0);

        if (reader.IsDBNull(1))
        {
            Console.WriteLine($"{courseName} - No grades yet");
            continue;
        }

        var average = reader.GetDecimal(1);
        var highest = GetGradeLetter(reader.GetDecimal(2));
        var lowest = GetGradeLetter(reader.GetDecimal(3));

        Console.WriteLine(
            $"{courseName} - Average: {average:F2} points | Highest: {highest} | Lowest: {lowest}");
    }
}

string GetGradeLetter(decimal points)
{
    return points switch
    {
        20m => "A",
        17.5m => "B",
        15m => "C",
        12.5m => "D",
        10m => "E",
        0m => "F",
        _ => "Unknown"
    };
}

// New Methods for Lab4

void ShowActiveCourses(SchoolLab2Context db)
{
    var courses = db.Courses
        .Where(course => course.IsActive)
        .OrderBy(course => course.CourseName)
        .ToList();

    if (courses.Count == 0)
    {
        Console.WriteLine("No active courses found.");
        return;
    }

    foreach (var course in courses)
    {
        Console.WriteLine(course.CourseName);
    }
}

void ShowTeachersPerDepartment(SchoolLab2Context db)
{
    var departments = db.Departments
        .OrderBy(department => department.DepartmentName)
        .Select(department => new
        {
            department.DepartmentName,
            TeacherCount = db.Staff.Count(person =>
                person.DepartmentId == department.DepartmentId &&
                (person.Role == "Teacher" || person.Role == "Lärare"))
        })
        .ToList();

    foreach (var department in departments)
    {
        Console.WriteLine($"{department.DepartmentName}: {department.TeacherCount}");
    }
}

void ShowStudentOverview(SchoolLab2Context db)
{
    var students = db.Students
        .OrderBy(student => student.LastName)
        .ThenBy(student => student.FirstName)
        .Select(student => new
        {
            student.StudentId,
            student.FirstName,
            student.LastName,
            student.Class.ClassName
        })
        .ToList();

    var coursesByStudent = db.CourseRegistrations
        .Join(db.Courses,
            registration => registration.CourseId,
            course => course.CourseId,
            (registration, course) => new
            {
                registration.StudentId,
                course.CourseName,
                GradeLetter = db.Grades
                    .Where(grade => grade.StudentId == registration.StudentId
                                    && grade.CourseId == registration.CourseId)
                    .Select(grade => grade.PossibleGrade.GradeLetter)
                    .FirstOrDefault()
            })
        .OrderBy(course => course.CourseName)
        .ToList()
        .ToLookup(course => course.StudentId);

    foreach (var student in students)
    {
        Console.WriteLine($"\n{student.FirstName} {student.LastName} — {student.ClassName}");

        var courses = coursesByStudent[student.StudentId];

        if (!courses.Any())
        {
            Console.WriteLine("  No course registrations");
        }

        foreach (var course in courses)
        {
            Console.WriteLine($"  {course.CourseName} — {course.GradeLetter ?? "No grade yet"}");
        }
    }
}

void SetGrade(SchoolLab2Context db)
{
    var registrations = (
        from registration in db.CourseRegistrations
        join student in db.Students on registration.StudentId equals student.StudentId
        join course in db.Courses on registration.CourseId equals course.CourseId
        where !db.Grades.Any(grade =>
            grade.StudentId == registration.StudentId &&
            grade.CourseId == registration.CourseId)
        orderby student.LastName, student.FirstName, course.CourseName
        select new
        {
            registration.StudentId,
            registration.CourseId,
            StudentName = student.FirstName + " " + student.LastName,
            course.CourseName
        }).ToList();

    if (registrations.Count == 0)
    {
        Console.WriteLine("No registrations are waiting for a grade.");
        return;
    }

    for (var i = 0; i < registrations.Count; i++)
    {
        var item = registrations[i];
        Console.WriteLine($"{i + 1}. {item.StudentName} — {item.CourseName}");
    }

    Console.Write("Choose a registration number: ");
    if (!int.TryParse(Console.ReadLine(), out var choice) ||
        choice < 1 || choice > registrations.Count)
    {
        Console.WriteLine("Choose a registration from the list.");
        return;
    }

    var selected = registrations[choice - 1];

    var teachers = db.Staff
        .Where(person => person.Role == "Teacher" || person.Role == "Lärare")
        .OrderBy(person => person.LastName)
        .ThenBy(person => person.FirstName)
        .ToList();

    if (teachers.Count == 0)
    {
        Console.WriteLine("No teachers are available.");
        return;
    }

    foreach (var teacher in teachers)
    {
        Console.WriteLine($"{teacher.StaffId}. {teacher.FirstName} {teacher.LastName}");
    }

    Console.Write("Enter the teacher ID: ");
    if (!int.TryParse(Console.ReadLine(), out var teacherId) ||
        !teachers.Any(teacher => teacher.StaffId == teacherId))
    {
        Console.WriteLine("Choose a teacher ID from the list.");
        return;
    }

    var possibleGrades = db.PossibleGrades.OrderBy(grade => grade.GradeLetter).ToList();

    Console.Write($"Enter a grade ({string.Join(", ", possibleGrades.Select(g => g.GradeLetter))}): ");
    var letter = Console.ReadLine()?.Trim().ToUpperInvariant();
    var possibleGrade = possibleGrades.FirstOrDefault(grade => grade.GradeLetter == letter);

    if (possibleGrade is null)
    {
        Console.WriteLine("Choose a grade letter from the list.");
        return;
    }

    try
    {
        db.Grades.Add(new Grade
        {
            StudentId = selected.StudentId,
            CourseId = selected.CourseId,
            TeacherId = teacherId,
            PossibleGradeId = possibleGrade.PossibleGradeId,
            GradeDate = DateOnly.FromDateTime(DateTime.Today)
        });

        db.SaveChanges();
        Console.WriteLine("Grade saved.");
    }
    catch (DbUpdateException)
    {
        Console.WriteLine("The grade could not be saved. Check if it has already been recorded.");
    }
}