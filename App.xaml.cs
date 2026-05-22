using System.Windows;
using InventoryWpfLab.Data;

namespace InventoryWpfLab;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        using var db = new InventoryDbContext();
        db.Database.EnsureCreated();
    }
}
