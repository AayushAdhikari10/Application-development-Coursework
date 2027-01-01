using System.Windows.Controls;

namespace StudentGradeManagement;

public partial class AssessmentView : UserControl
{
    public AssessmentView()
    {
        InitializeComponent();
        var vm = new AssessmentViewModel();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }
}
