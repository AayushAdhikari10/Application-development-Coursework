using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagement;

public class AssessmentService
{
    public async Task<List<AssessmentComponent>> GetAsync(int subjectId)
    {
        using var db = new AppDbContext();
        return await db.Components.Where(x => x.SubjectId == subjectId).ToListAsync();
    }

    public async Task SaveAsync(AssessmentComponent c)
    {
        if (c.SubjectId == 0 || string.IsNullOrWhiteSpace(c.Name)) throw new AppException("Select a subject and enter a name.");
        if (c.MaxMarks <= 0) throw new AppException("Maximum marks must be greater than zero.");
        if (c.Weighting <= 0 || c.Weighting > 100) throw new AppException("Weighting must be between 0 and 100.");

        using var db = new AppDbContext();
        var others = await db.Components.Where(x => x.SubjectId == c.SubjectId && x.Id != c.Id).ToListAsync();
        if (others.Any(x => x.Name.Equals(c.Name, StringComparison.OrdinalIgnoreCase)))
            throw new AppException("This component already exists for the subject.");
        if (others.Sum(x => x.Weighting) + c.Weighting > 100)
            throw new AppException("Total weighting cannot be more than 100%.");
        if (c.Id != 0 && await db.Marks.AnyAsync(x => x.AssessmentComponentId == c.Id))
            throw new AppException("Marks already exist for this component, so it cannot be changed.");
        db.Components.Update(c);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = new AppDbContext();
        if (await db.Marks.AnyAsync(x => x.AssessmentComponentId == id))
            throw new AppException("Marks already exist for this component, so it cannot be deleted.");
        await db.Components.Where(x => x.Id == id).ExecuteDeleteAsync();
    }
}
