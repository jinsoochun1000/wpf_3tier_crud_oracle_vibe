using System.Windows;
namespace Board.Desktop.Services;
public interface IDialogService { bool Confirm(string message); }
public sealed class DialogService : IDialogService
{
    public bool Confirm(string message) => MessageBox.Show(Application.Current.MainWindow, message, "게시판 확인",
        MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
}
