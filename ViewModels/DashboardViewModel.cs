using CommunityToolkit.Mvvm.ComponentModel;

namespace StudentGradeManagement;

// One bar: label on the left, bar in the middle, text on the right
public record BarRow(string Label, double Percent, string Text);

public partial class DashboardViewModel : ObservableObject
{
    private readonly DashboardService _service = new();
    [ObservableProperty] private string studentCount = "0", subjectCount = "0", average = "--", passRate = "--";
    [ObservableProperty] private string message = "", supportMessage = "";
    [ObservableProperty] private List<BarRow> grades = new();
    [ObservableProperty] private List<BarRow> subjects = new();
    [ObservableProperty] private List<SubjectResult> support = new();

    // Runs every time the Dashboard tab is opened, so the numbers are always up to date
    public Task LoadAsync() => Ui.Run(async () =>
    {
        var data = await _service.GetAsync();
        var results = data.Results;
        StudentCount = data.StudentCount.ToString();
        SubjectCount = data.SubjectCount.ToString();
        Average = results.Count == 0 ? "--" : $"{results.Average(x => x.Percentage):0.0}%";
        PassRate = results.Count == 0 ? "--" : $"{100.0 * results.Count(x => x.Passed) / results.Count:0.0}%";
        Message = results.Count == 0
            ? "No complete results yet. Enter all marks for a student in Marks Entry to see the analysis."
            : $"Based on {results.Count} complete subject result(s).";

        Grades = data.Criteria.Select(g =>
        {
            var count = results.Count(x => x.Grade.Id == g.Id);
            return new BarRow(g.Grade, results.Count == 0 ? 0 : 100.0 * count / results.Count, count.ToString());
        }).ToList();

        Subjects = results.GroupBy(x => x.Subject.Id).Select(g =>
        {
            var avg = (double)g.Average(x => x.Percentage);
            return new BarRow(g.First().Subject.Name, avg, $"{avg:0.0}%");
        }).OrderBy(x => x.Label).ToList();

        Support = results.Where(x => !x.Passed).OrderBy(x => x.Percentage).ToList();
        SupportMessage = results.Count > 0 && Support.Count == 0 ? "No student is failing a subject." : "";
    });
}
