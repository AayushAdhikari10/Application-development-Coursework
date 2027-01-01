using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagement;

public partial class StudentViewModel : ObservableObject
{
    private readonly StudentService _service = new();
    private int _id;
    [ObservableProperty] private List<Student> students = new();
    [ObservableProperty] private List<Programme> programmes = new();
    [ObservableProperty] private List<Semester> semesters = new();
    [ObservableProperty] private Student? selected;
    [ObservableProperty] private string search = "", number = "", fullName = "", email = "", contact = "", className = "";
    [ObservableProperty] private int programmeId, semesterId;
    [ObservableProperty] private DateTime registrationDate = DateTime.Today;

    public Task LoadAsync() => Ui.Run(async () =>
    {
        using var db = new AppDbContext();
        Programmes = await db.Programmes.ToListAsync();
        Semesters = await db.Semesters.ToListAsync();
        Clear();
        Students = await _service.GetAsync(Search);
    });

    partial void OnSearchChanged(string value) => _ = Ui.Run(async () => Students = await _service.GetAsync(value));

    partial void OnSelectedChanged(Student? value)
    {
        if (value == null) return;
        _id = value.Id; Number = value.StudentNumber; FullName = value.FullName; Email = value.Email;
        Contact = value.Contact; ClassName = value.ClassName; ProgrammeId = value.ProgrammeId;
        SemesterId = value.SemesterId; RegistrationDate = value.RegistrationDate;
    }

    [RelayCommand]
    private void Clear()
    {
        Selected = null; _id = 0; Number = FullName = Email = Contact = ClassName = "";
        ProgrammeId = SemesterId = 0; RegistrationDate = DateTime.Today;
    }

    [RelayCommand] private Task Add() => Save(0);

    [RelayCommand]
    private Task Update() => _id == 0 ? Ui.Run(() => throw new AppException("Select a student first.")) : Save(_id);

    private Task Save(int id) => Ui.Run(async () =>
    {
        await _service.SaveAsync(new Student
        {
            Id = id, StudentNumber = Number.Trim(), FullName = FullName.Trim(), Email = Email.Trim(),
            Contact = Contact.Trim(), ClassName = ClassName.Trim(), ProgrammeId = ProgrammeId,
            SemesterId = SemesterId, RegistrationDate = RegistrationDate
        });
        Clear();
        Students = await _service.GetAsync(Search);
    }, "Student saved.");

    [RelayCommand]
    private async Task Delete()
    {
        if (_id == 0 || !Ui.Confirm($"Delete {FullName} and all of their marks?")) return;
        await Ui.Run(async () =>
        {
            await _service.DeleteAsync(_id);
            Clear();
            Students = await _service.GetAsync(Search);
        }, "Student deleted.");
    }
}
