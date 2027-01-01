using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace StudentGradeManagement;

public partial class MarkRow : ObservableObject
{
    public required AssessmentComponent Component { get; init; }
    [ObservableProperty] private string obtained = "";
}

public partial class MarksViewModel : ObservableObject
{
    private readonly GradeCalculationService _service = new();
    private List<GradingCriteria> _criteria = new();
    [ObservableProperty] private List<Student> students = new();
    [ObservableProperty] private List<Subject> subjects = new();
    [ObservableProperty] private List<MarkRow> rows = new();
    [ObservableProperty] private Student? student;
    [ObservableProperty] private Subject? subject;
    [ObservableProperty] private string result = "";

    public Task LoadAsync() => Ui.Run(async () =>
    {
        Student = null;
        _criteria = await _service.CriteriaAsync();
        Students = await new StudentService().GetAsync("");
    });

    partial void OnStudentChanged(Student? value) => _ = Ui.Run(async () =>
    {
        Subject = null;
        Subjects = value == null ? new() : await new SubjectService().ForStudentAsync(value);
    });

    partial void OnSubjectChanged(Subject? value) => _ = Ui.Run(async () =>
    {
        Rows = new(); Result = "";
        if (value == null || Student == null) return;
        var marks = await _service.GetMarksAsync(Student.Id);
        var list = (await new AssessmentService().GetAsync(value.Id)).Select(c => new MarkRow
        {
            Component = c,
            Obtained = marks.FirstOrDefault(m => m.AssessmentComponentId == c.Id)?.Obtained.ToString() ?? ""
        }).ToList();
        list.ForEach(r => r.PropertyChanged += (_, _) => Calculate());
        Rows = list;
        Calculate();
    });

    private void Calculate()
    {
        decimal total = 0, max = 0, percentage = 0;
        if (Rows.Count == 0 || Rows.Sum(r => r.Component.Weighting) != 100)
        {
            Result = "Incomplete: assessment weightings must total 100%.";
            return;
        }
        foreach (var r in Rows)
        {
            if (!decimal.TryParse(r.Obtained, out var v) || v < 0 || v > r.Component.MaxMarks)
            {
                Result = "Incomplete: enter a valid mark for every component.";
                return;
            }
            total += v;
            max += r.Component.MaxMarks;
            percentage += v / r.Component.MaxMarks * r.Component.Weighting;
        }
        percentage = Math.Round(percentage, 2);
        var grade = _criteria.First(g => percentage >= g.MinPercentage);
        Result = $"Total: {total}/{max}    Percentage: {percentage}%    Grade: {grade.Grade}    Grade point: {grade.GradePoint:0.0}";
    }

    [RelayCommand]
    private Task Save() => Ui.Run(async () =>
    {
        if (Student == null || Subject == null) throw new AppException("Select a student and subject.");
        var values = new Dictionary<int, decimal?>();
        foreach (var r in Rows)
        {
            if (string.IsNullOrWhiteSpace(r.Obtained)) values[r.Component.Id] = null;
            else if (decimal.TryParse(r.Obtained, out var v)) values[r.Component.Id] = v;
            else throw new AppException($"{r.Component.Name}: enter a number.");
        }
        await _service.SaveAsync(Student, Subject.Id, values);
        Calculate();
    }, "Marks saved.");
}
