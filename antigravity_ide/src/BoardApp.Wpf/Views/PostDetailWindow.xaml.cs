using BoardApp.Shared.Dtos;
using BoardApp.Client.ViewModels;
using Wpf.Ui.Controls;

namespace BoardApp.Client.Views;

public partial class PostDetailWindow : FluentWindow
{
    public PostDetailWindow(PostDetailViewModel viewModel, PostDto post)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.LoadPost(post);
        viewModel.CloseAction = (result) =>
        {
            DialogResult = result;
            Close();
        };
    }
}

