using System.Windows;
using BoardApp.Shared.Dtos;
using BoardApp.Client.ViewModels;
using BoardApp.Client.Views;
using Microsoft.Extensions.DependencyInjection;

namespace BoardApp.Client.Services;

public class WindowService : IWindowService
{
    private readonly IServiceProvider _serviceProvider;

    public WindowService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void ShowMainWindow()
    {
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        var currentLoginWindow = Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();

        Application.Current.MainWindow = mainWindow;
        mainWindow.Show();

        currentLoginWindow?.Close();
    }

    public void ShowLoginWindow()
    {
        var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
        var currentMainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();

        Application.Current.MainWindow = loginWindow;
        loginWindow.Show();

        currentMainWindow?.Close();
    }

    public bool? ShowCreatePostDialog()
    {
        var viewModel = _serviceProvider.GetRequiredService<PostCreateViewModel>();
        var dialog = new PostCreateWindow(viewModel)
        {
            Owner = Application.Current.MainWindow
        };
        return dialog.ShowDialog();
    }

    public bool? ShowDetailPostDialog(PostDto post)
    {
        var viewModel = _serviceProvider.GetRequiredService<PostDetailViewModel>();
        var dialog = new PostDetailWindow(viewModel, post)
        {
            Owner = Application.Current.MainWindow
        };
        return dialog.ShowDialog();
    }

    public bool? ShowEditPostDialog(PostDto post)
    {
        var viewModel = _serviceProvider.GetRequiredService<PostEditViewModel>();
        var dialog = new PostEditWindow(viewModel, post)
        {
            Owner = Application.Current.MainWindow
        };
        return dialog.ShowDialog();
    }

    public bool ShowConfirmation(string title, string message)
    {
        var result = MessageBox.Show(
            Application.Current.MainWindow,
            message,
            title,
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
        return result == MessageBoxResult.Yes;
    }

    public void ShowMessage(string title, string message)
    {
        MessageBox.Show(
            Application.Current.MainWindow ?? Application.Current.Windows.OfType<Window>().FirstOrDefault()!,
            message,
            title,
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}

