using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagement;

public class GradeCalculationService
{
    public async Task<List<StudentMark>> GetMarksAsync(int studentId)
    {
        using var db = new AppDbContext();
        return await db.Marks.Where(x => x.StudentId == studentId).ToListAsync();
    }

    // A null value means the mark has not been entered
    public async Task SaveAsync(Student student, int subjectId, Dictionary<int, decimal?> values)
    {
        using var db = new AppDbContext();
        if (!await db.Offerings.AnyAsync(x => x.SubjectId == subjectId && x.ProgrammeId == student.ProgrammeId && x.SemesterId == student.SemesterId))
            throw new AppException("This subject is not available for the student.");
        var components = await db.Components.Where(x => x.SubjectId == subjectId).ToListAsync();
        if (components.Sum(x => x.Weighting) != 100)
            throw new AppException("Set the subject's total weighting to 100% first.");

        foreach (var c in components)
        {
            var value = values.GetValueOrDefault(c.Id);
            if (value < 0 || value > c.MaxMarks)
                throw new AppException($"{c.Name}: marks must be between 0 and {c.MaxMarks}.");
            var mark = await db.Marks.FirstOrDefaultAsync(x => x.StudentId == student.Id && x.AssessmentComponentId == c.Id);
            if (value is null) { if (mark != null) db.Marks.Remove(mark); }
            else if (mark != null) mark.Obtained = value.Value;
            else db.Marks.Add(new StudentMark { StudentId = student.Id, AssessmentComponentId = c.Id, Obtained = value.Value });
        }
        await db.SaveChangesAsync();
    }

    public async Task<List<GradingCriteria>> CriteriaAsync()
    {
        using var db = new AppDbContext();
        return (await db.Grades.ToListAsync()).OrderByDescending(x => x.MinPercentage).ToList();
    }
}
