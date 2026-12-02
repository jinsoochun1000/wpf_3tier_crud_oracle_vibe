using System.Windows;
using System.Windows.Input;
using BoardApp.Shared.Dtos;
using BoardApp.Client.ViewModels;
using Wpf.Ui.Controls;

namespace BoardApp.Client;

public partial class MainWindow : FluentWindow
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;

        Loaded += async (s, e) =>
        {
            await _viewModel.InitializeAsync();
        };
    }

    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel.SelectedPost != null)
        {
            _viewModel.ViewDetailCommand.Execute(_viewModel.SelectedPost);
        }
    }
}
