using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace StudentGradeManagement;

public partial class AssessmentViewModel : ObservableObject
{
    private readonly AssessmentService _service = new();
    private int _id;
    [ObservableProperty] private List<Subject> subjects = new();
    [ObservableProperty] private List<AssessmentComponent> components = new();
    [ObservableProperty] private Subject? subject;
    [ObservableProperty] private AssessmentComponent? selected;
    [ObservableProperty] private string name = "", maxMarks = "", weighting = "", total = "";

    public Task LoadAsync() => Ui.Run(async () =>
    {
        Subject = null;
        Subjects = await new SubjectService().GetAsync();
    });

    partial void OnSubjectChanged(Subject? value) => _ = Ui.Run(Refresh);

    partial void OnSelectedChanged(AssessmentComponent? value)
    {
        if (value == null) return;
        _id = value.Id; Name = value.Name;
        MaxMarks = value.MaxMarks.ToString(); Weighting = value.Weighting.ToString();
    }

    private async Task Refresh()
    {
        Clear();
        Components = Subject == null ? new() : await _service.GetAsync(Subject.Id);
        Total = $"Total weighting: {Components.Sum(x => x.Weighting)}% (must be 100%)";
    }

    [RelayCommand]
    private void Clear() { Selected = null; _id = 0; Name = MaxMarks = Weighting = ""; }

    [RelayCommand] private Task Add() => Save(0);

    [RelayCommand]
    private Task Update() => _id == 0 ? Ui.Run(() => throw new AppException("Select a component first.")) : Save(_id);

    private Task Save(int id) => Ui.Run(async () =>
    {
        if (!decimal.TryParse(MaxMarks, out var max) || !decimal.TryParse(Weighting, out var weight))
            throw new AppException("Maximum marks and weighting must be numbers.");
        await _service.SaveAsync(new AssessmentComponent
        {
            Id = id, SubjectId = Subject?.Id ?? 0, Name = Name.Trim(), MaxMarks = max, Weighting = weight
        });
        await Refresh();
    }, "Component saved.");

    [RelayCommand]
    private async Task Delete()
    {
        if (_id == 0 || !Ui.Confirm($"Delete {Name}?")) return;
        await Ui.Run(async () => { await _service.DeleteAsync(_id); await Refresh(); }, "Component deleted.");
    }
}
