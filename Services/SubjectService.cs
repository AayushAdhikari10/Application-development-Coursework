using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagement;

public class SubjectService
{
    public async Task<List<Subject>> GetAsync()
    {
        using var db = new AppDbContext();
        return await db.Subjects.OrderBy(x => x.Code).ToListAsync();
    }

    public async Task SaveAsync(Subject s)
    {
        if (string.IsNullOrWhiteSpace(s.Code) || string.IsNullOrWhiteSpace(s.Name))
            throw new AppException("Subject code and name are required.");
        using var db = new AppDbContext();
        if (await db.Subjects.AnyAsync(x => x.Id != s.Id && x.Code == s.Code))
            throw new AppException("This subject code already exists.");
        db.Subjects.Update(s);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = new AppDbContext();
        if (await db.Marks.AnyAsync(x => x.AssessmentComponent!.SubjectId == id))
            throw new AppException("This subject has marks, so it cannot be deleted.");
        await db.Subjects.Where(x => x.Id == id).ExecuteDeleteAsync();
    }

    public async Task<List<SubjectOffering>> OfferingsAsync(int subjectId)
    {
        using var db = new AppDbContext();
        return await db.Offerings.Include(x => x.Programme).Include(x => x.Semester)
            .Where(x => x.SubjectId == subjectId).ToListAsync();
    }

    public async Task AssignAsync(int subjectId, int programmeId, int semesterId)
    {
        if (subjectId == 0 || programmeId == 0 || semesterId == 0)
            throw new AppException("Select a subject, programme and semester.");
        using var db = new AppDbContext();
        if (await db.Offerings.AnyAsync(x => x.SubjectId == subjectId && x.ProgrammeId == programmeId && x.SemesterId == semesterId))
            throw new AppException("This assignment already exists.");
        db.Offerings.Add(new SubjectOffering { SubjectId = subjectId, ProgrammeId = programmeId, SemesterId = semesterId });
        await db.SaveChangesAsync();
    }

    public async Task UnassignAsync(int id)
    {
        using var db = new AppDbContext();
        await db.Offerings.Where(x => x.Id == id).ExecuteDeleteAsync();
    }

    public async Task<List<Subject>> ForStudentAsync(Student s)
    {
        using var db = new AppDbContext();
        return await db.Offerings.Where(x => x.ProgrammeId == s.ProgrammeId && x.SemesterId == s.SemesterId)
            .Select(x => x.Subject!).ToListAsync();
    }
}
