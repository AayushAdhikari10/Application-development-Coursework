using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagement;

public partial class SubjectViewModel : ObservableObject
{
    private readonly SubjectService _service = new();
    private int _id;
    [ObservableProperty] private List<Subject> subjects = new();
    [ObservableProperty] private List<SubjectOffering> offerings = new();
    [ObservableProperty] private List<Programme> programmes = new();
    [ObservableProperty] private List<Semester> semesters = new();
    [ObservableProperty] private Subject? selected;
    [ObservableProperty] private SubjectOffering? selectedOffering;
    [ObservableProperty] private string code = "", name = "";
    [ObservableProperty] private int programmeId, semesterId;

    public Task LoadAsync() => Ui.Run(async () =>
    {
        using var db = new AppDbContext();
        Programmes = await db.Programmes.ToListAsync();
        Semesters = await db.Semesters.ToListAsync();
        Clear();
        Subjects = await _service.GetAsync();
    });

    partial void OnSelectedChanged(Subject? value)
    {
        if (value == null) return;
        _id = value.Id; Code = value.Code; Name = value.Name;
        _ = Ui.Run(async () => Offerings = await _service.OfferingsAsync(value.Id));
    }

    [RelayCommand]
    private void Clear() { Selected = null; _id = 0; Code = Name = ""; Offerings = new(); }

    [RelayCommand] private Task Add() => Save(0);

    [RelayCommand]
    private Task Update() => _id == 0 ? Ui.Run(() => throw new AppException("Select a subject first.")) : Save(_id);

    private Task Save(int id) => Ui.Run(async () =>
    {
        await _service.SaveAsync(new Subject { Id = id, Code = Code.Trim(), Name = Name.Trim() });
        Clear();
        Subjects = await _service.GetAsync();
    }, "Subject saved.");

    [RelayCommand]
    private async Task Delete()
    {
        if (_id == 0 || !Ui.Confirm($"Delete {Name}?")) return;
        await Ui.Run(async () =>
        {
            await _service.DeleteAsync(_id);
            Clear();
            Subjects = await _service.GetAsync();
        }, "Subject deleted.");
    }

    [RelayCommand]
    private Task Assign() => Ui.Run(async () =>
    {
        await _service.AssignAsync(_id, ProgrammeId, SemesterId);
        Offerings = await _service.OfferingsAsync(_id);
    });

    [RelayCommand]
    private async Task Unassign()
    {
        if (SelectedOffering == null || !Ui.Confirm("Remove this assignment?")) return;
        await Ui.Run(async () =>
        {
            await _service.UnassignAsync(SelectedOffering.Id);
            Offerings = await _service.OfferingsAsync(_id);
        });
    }
}
