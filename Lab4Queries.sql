USE SchoolLab2;

-- Show all staff and count full years since their hire date.
SELECT CONCAT(s.FirstName, N' ', s.LastName) AS StaffName,
       s.Role,
       d.DepartmentName,
       y.YearsSinceHire - CASE
           WHEN DATEADD(year, y.YearsSinceHire, s.HireDate) > today.Today THEN 1
           ELSE 0
       END AS FullYearsEmployed
FROM dbo.Staff AS s
LEFT JOIN dbo.Department AS d ON d.DepartmentID = s.DepartmentID
CROSS APPLY (VALUES (CAST(GETDATE() AS date))) AS today(Today)
CROSS APPLY (VALUES (DATEDIFF(year, s.HireDate, today.Today))) AS y(YearsSinceHire)
ORDER BY s.LastName, s.FirstName, s.StaffID;

-- Show students whose course registration is ongoing and has no grade.
SELECT CONCAT(s.FirstName, N' ', s.LastName) AS StudentName,
       cl.ClassName,
       c.CourseName
FROM dbo.CourseRegistration AS r
INNER JOIN dbo.Student AS s ON s.StudentID = r.StudentID
INNER JOIN dbo.Class AS cl ON cl.ClassID = s.ClassID
INNER JOIN dbo.Course AS c ON c.CourseID = r.CourseID
WHERE r.IsCompleted = 0
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.Grade AS g
      WHERE g.StudentID = r.StudentID AND g.CourseID = r.CourseID
  )
ORDER BY s.LastName, s.FirstName, c.CourseName;

-- Show the total and average monthly salary and staff count for each department.
SELECT d.DepartmentName,
       COALESCE(SUM(s.MonthlySalary), 0) AS TotalMonthlySalary,
       AVG(s.MonthlySalary) AS AverageMonthlySalary,
       COUNT(s.StaffID) AS StaffCount
FROM dbo.Department AS d
LEFT JOIN dbo.Staff AS s ON s.DepartmentID = d.DepartmentID
GROUP BY d.DepartmentID, d.DepartmentName
ORDER BY d.DepartmentName;

-- Count grades for every teacher, including teachers who have given none.
SELECT CONCAT(t.FirstName, N' ', t.LastName) AS TeacherName,
       COUNT(g.TeacherID) AS GradesGiven
FROM dbo.Staff AS t
LEFT JOIN dbo.Grade AS g ON g.TeacherID = t.StaffID
WHERE t.Role IN (N'Teacher', N'Lärare')
GROUP BY t.StaffID, t.FirstName, t.LastName
ORDER BY t.LastName, t.FirstName, t.StaffID;
