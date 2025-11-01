using Avalonia.Controls;
using K8sManager.ViewModels;

namespace K8sManager.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
