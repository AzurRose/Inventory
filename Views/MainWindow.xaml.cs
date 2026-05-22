using System.Windows;
using InventoryWpfLab.ViewModels;

namespace InventoryWpfLab.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
