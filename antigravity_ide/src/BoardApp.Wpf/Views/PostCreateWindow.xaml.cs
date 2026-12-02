using BoardApp.Client.ViewModels;
using Wpf.Ui.Controls;

namespace BoardApp.Client.Views;

public partial class PostCreateWindow : FluentWindow
{
    public PostCreateWindow(PostCreateViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.CloseAction = (result) =>
        {
            DialogResult = result;
            Close();
        };
    }
}

