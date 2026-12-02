using BoardApp.Shared.Dtos;

namespace BoardApp.Client.Services;

public interface IWindowService
{
    void ShowMainWindow();
    void ShowLoginWindow();
    bool? ShowCreatePostDialog();
    bool? ShowDetailPostDialog(PostDto post);
    bool? ShowEditPostDialog(PostDto post);
    bool ShowConfirmation(string title, string message);
    void ShowMessage(string title, string message);
}

