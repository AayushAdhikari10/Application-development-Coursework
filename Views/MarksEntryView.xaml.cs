using System.Windows.Controls;

namespace StudentGradeManagement;

public partial class MarksEntryView : UserControl
{
    public MarksEntryView()
    {
        InitializeComponent();
        var vm = new MarksViewModel();
        DataContext = vm;
        Loaded += async (_, _) => await vm.LoadAsync();
    }
}
