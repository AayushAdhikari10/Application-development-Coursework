using System.Windows.Controls;

namespace StudentGradeManagement;

public partial class StudentView : UserControl
{
    public StudentView()
    {
        InitializeComponent();
        var vm = new StudentViewModel();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }
}
