USE SchoolLab2;

SELECT c.ClassName,
       CONCAT(t.FirstName, N' ', t.LastName) AS TeacherName,
       COUNT(s.StudentID) AS StudentCount
FROM dbo.Class AS c
INNER JOIN dbo.Staff AS t ON t.StaffID = c.ResponsibleTeacherID
LEFT JOIN dbo.Student AS s ON s.ClassID = c.ClassID
GROUP BY c.ClassID, c.ClassName, t.FirstName, t.LastName
ORDER BY c.ClassName;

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
