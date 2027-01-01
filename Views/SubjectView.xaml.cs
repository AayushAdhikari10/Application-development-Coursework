using System.Windows.Controls;

namespace StudentGradeManagement;

public partial class SubjectView : UserControl
{
    public SubjectView()
    {
        InitializeComponent();
        var vm = new SubjectViewModel();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }
}
