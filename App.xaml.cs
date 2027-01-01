using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace StudentGradeManagement;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        using var db = new AppDbContext();
        if (!db.Database.GetMigrations().Any())
        {
            MessageBox.Show("No migration found. See README.md, step 3.");
            Environment.Exit(1);
        }
        db.Database.Migrate();   // creates or updates grades.db
    }
}
