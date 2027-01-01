namespace StudentGradeManagement;

public class Programme { public int Id { get; set; } public string Name { get; set; } = ""; }
public class Semester { public int Id { get; set; } public string Name { get; set; } = ""; }

public class Student
{
    public int Id { get; set; }
    public string StudentNumber { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Contact { get; set; } = "";
    public string ClassName { get; set; } = "";
    public DateTime RegistrationDate { get; set; } = DateTime.Today;
    public int ProgrammeId { get; set; }
    public Programme? Programme { get; set; }
    public int SemesterId { get; set; }
    public Semester? Semester { get; set; }
}

public class Subject
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}

// Links one subject to a programme and semester
public class SubjectOffering
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public int ProgrammeId { get; set; }
    public Programme? Programme { get; set; }
    public int SemesterId { get; set; }
    public Semester? Semester { get; set; }
}

public class AssessmentComponent
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal MaxMarks { get; set; }
    public decimal Weighting { get; set; }
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
}

public class StudentMark
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    public int AssessmentComponentId { get; set; }
    public AssessmentComponent? AssessmentComponent { get; set; }
    public decimal Obtained { get; set; }
}

public class GradingCriteria
{
    public int Id { get; set; }
    public string Grade { get; set; } = "";
    public decimal MinPercentage { get; set; }
    public decimal GradePoint { get; set; }
}
