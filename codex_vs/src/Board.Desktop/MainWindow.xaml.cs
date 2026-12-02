using System.ComponentModel;
using System.Windows;
using Board.Desktop.ViewModels;
namespace Board.Desktop;
public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); }
    protected override void OnClosing(CancelEventArgs e)
    {
        if (DataContext is ShellViewModel shell && !shell.CanClose()) e.Cancel = true;
        base.OnClosing(e);
    }
}
