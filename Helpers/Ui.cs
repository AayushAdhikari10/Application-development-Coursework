using System.Windows;

namespace StudentGradeManagement;

public class AppException(string message) : Exception(message);

public static class Ui
{
    public static async Task Run(Func<Task> action, string? success = null)
    {
        try
        {
            await action();
            if (success != null) MessageBox.Show(success, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (AppException ex) { MessageBox.Show(ex.Message, "Check input", MessageBoxButton.OK, MessageBoxImage.Warning); }
        catch (Exception ex) { MessageBox.Show(ex.GetBaseException().Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    public static bool Confirm(string text) =>
        MessageBox.Show(text, "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
}
