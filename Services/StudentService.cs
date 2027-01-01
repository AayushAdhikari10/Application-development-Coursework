using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagement;

public class StudentService
{
    public async Task<List<Student>> GetAsync(string search)
    {
        using var db = new AppDbContext();
        var all = await db.Students.Include(s => s.Programme).Include(s => s.Semester).ToListAsync();
        bool Has(string v) => v.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase);
        return all.Where(s => Has(s.StudentNumber) || Has(s.FullName) || Has(s.Programme!.Name)).ToList();
    }

    public async Task SaveAsync(Student s)
    {
        if (new[] { s.StudentNumber, s.FullName, s.Email, s.Contact, s.ClassName }.Any(string.IsNullOrWhiteSpace)
            || s.ProgrammeId == 0 || s.SemesterId == 0)
            throw new AppException("Please fill in all fields.");
        if (!MailAddress.TryCreate(s.Email, out var mail) || mail.Address != s.Email || !mail.Host.Contains('.'))
            throw new AppException("Email format is not valid.");
        if (s.Contact.Length < 7 || !s.Contact.All(c => char.IsDigit(c) || c is '+' or '-' or ' '))
            throw new AppException("Contact number is not valid.");

        using var db = new AppDbContext();
        if (await db.Students.AnyAsync(x => x.Id != s.Id && x.StudentNumber == s.StudentNumber))
            throw new AppException("This Student ID already exists.");
        if (await db.Students.AnyAsync(x => x.Id != s.Id && x.Email == s.Email))
            throw new AppException("This email is already registered.");
        db.Students.Update(s);   // Id 0 = insert, otherwise update
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = new AppDbContext();
        await db.Students.Where(x => x.Id == id).ExecuteDeleteAsync();
    }
}
