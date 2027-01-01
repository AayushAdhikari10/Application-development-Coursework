using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagement;

public class AppDbContext : DbContext
{
    public DbSet<Programme> Programmes => Set<Programme>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<SubjectOffering> Offerings => Set<SubjectOffering>();
    public DbSet<AssessmentComponent> Components => Set<AssessmentComponent>();
    public DbSet<StudentMark> Marks => Set<StudentMark>();
    public DbSet<GradingCriteria> Grades => Set<GradingCriteria>();

    protected override void OnConfiguring(DbContextOptionsBuilder o) =>
        o.UseSqlite($"Data Source={AppContext.BaseDirectory}grades.db");

    // SQLite has no decimal type, so store as double for correct comparisons
    protected override void ConfigureConventions(ModelConfigurationBuilder c) =>
        c.Properties<decimal>().HaveConversion<double>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Student>().Property(x => x.StudentNumber).UseCollation("NOCASE");
        m.Entity<Student>().Property(x => x.Email).UseCollation("NOCASE");
        m.Entity<Student>().HasIndex(x => x.StudentNumber).IsUnique();
        m.Entity<Student>().HasIndex(x => x.Email).IsUnique();
        m.Entity<Subject>().Property(x => x.Code).UseCollation("NOCASE");
        m.Entity<Subject>().HasIndex(x => x.Code).IsUnique();
        m.Entity<SubjectOffering>().HasIndex(x => new { x.SubjectId, x.ProgrammeId, x.SemesterId }).IsUnique();
        m.Entity<AssessmentComponent>().Property(x => x.Name).UseCollation("NOCASE");
        m.Entity<AssessmentComponent>().HasIndex(x => new { x.SubjectId, x.Name }).IsUnique();
        m.Entity<AssessmentComponent>().ToTable(t => t.HasCheckConstraint("CK_Component", "MaxMarks > 0 AND Weighting > 0 AND Weighting <= 100"));
        m.Entity<StudentMark>().HasIndex(x => new { x.StudentId, x.AssessmentComponentId }).IsUnique();
        m.Entity<StudentMark>().ToTable(t => t.HasCheckConstraint("CK_Mark", "Obtained >= 0"));

        // Sample data: change these to match your college
        m.Entity<Programme>().HasData(
            new Programme { Id = 1, Name = "BSc (Hons) Computing" },
            new Programme { Id = 2, Name = "BBA" });
        m.Entity<Semester>().HasData(Enumerable.Range(1, 6).Select(i => new Semester { Id = i, Name = $"Semester {i}" }));
        m.Entity<GradingCriteria>().HasData(
            new GradingCriteria { Id = 1, Grade = "A", MinPercentage = 70, GradePoint = 4 },
            new GradingCriteria { Id = 2, Grade = "B", MinPercentage = 60, GradePoint = 3 },
            new GradingCriteria { Id = 3, Grade = "C", MinPercentage = 50, GradePoint = 2 },
            new GradingCriteria { Id = 4, Grade = "D", MinPercentage = 40, GradePoint = 1 },
            new GradingCriteria { Id = 5, Grade = "F", MinPercentage = 0, GradePoint = 0 });
    }
}
