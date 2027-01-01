using System.Windows.Controls;

namespace StudentGradeManagement;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        var vm = new DashboardViewModel();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }
}
