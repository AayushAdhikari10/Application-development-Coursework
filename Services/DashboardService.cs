using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagement;

// One finished result: one student in one subject, with every mark entered
public record SubjectResult(Student Student, Subject Subject, decimal Percentage, GradingCriteria Grade)
{
    public bool Passed => Grade.GradePoint > 0;   // F has grade point 0
}

public class DashboardData
{
    public int StudentCount { get; init; }
    public int SubjectCount { get; init; }
    public List<GradingCriteria> Criteria { get; init; } = new();
    public List<SubjectResult> Results { get; init; } = new();
}

public class DashboardService
{
    public async Task<DashboardData> GetAsync()
    {
        using var db = new AppDbContext();
        var criteria = await new GradeCalculationService().CriteriaAsync();
        var components = await db.Components.ToListAsync();
        var marks = await db.Marks.Include(x => x.Student).Include(x => x.AssessmentComponent)
            .ThenInclude(x => x!.Subject).ToListAsync();

        var results = new List<SubjectResult>();
        foreach (var group in marks.GroupBy(x => new { x.StudentId, x.AssessmentComponent!.SubjectId }))
        {
            // Same rule as Marks Entry: weighting must be 100% and every component needs a mark
            var needed = components.Where(x => x.SubjectId == group.Key.SubjectId).ToList();
            if (needed.Sum(x => x.Weighting) != 100 || group.Count() != needed.Count) continue;

            var percentage = Math.Round(group.Sum(x =>
                x.Obtained / x.AssessmentComponent!.MaxMarks * x.AssessmentComponent.Weighting), 2);
            var first = group.First();
            results.Add(new SubjectResult(first.Student!, first.AssessmentComponent!.Subject!, percentage,
                criteria.First(x => percentage >= x.MinPercentage)));
        }

        return new DashboardData
        {
            StudentCount = await db.Students.CountAsync(),
            SubjectCount = await db.Subjects.CountAsync(),
            Criteria = criteria,
            Results = results
        };
    }
}
