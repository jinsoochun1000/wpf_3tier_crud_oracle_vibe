using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BoardApp.Shared.Dtos;
using BoardApp.Client.Services;

namespace BoardApp.Client.ViewModels;

public partial class PostDetailViewModel : ObservableObject
{
    private readonly IApiClientService _apiClient;
    private readonly IAuthContext _authContext;
    private readonly IWindowService _windowService;

    [ObservableProperty]
    private PostDto? _post;

    [ObservableProperty]
    private bool _canEditOrDelete;

    [ObservableProperty]
    private bool _isLoading;

    public Action<bool?>? CloseAction { get; set; }

    public PostDetailViewModel(
        IApiClientService apiClient,
        IAuthContext authContext,
        IWindowService windowService)
    {
        _apiClient = apiClient;
        _authContext = authContext;
        _windowService = windowService;
    }

    public void LoadPost(PostDto post)
    {
        Post = post;
        var currentUser = _authContext.CurrentUser;
        CanEditOrDelete = currentUser != null &&
            (currentUser.UserId == post.UserId || currentUser.Role == "ROLE_ADMIN");
    }

    [RelayCommand]
    private void Edit()
    {
        if (Post == null) return;
        var result = _windowService.ShowEditPostDialog(Post);
        if (result == true)
        {
            CloseAction?.Invoke(true);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Post == null) return;

        bool confirm = _windowService.ShowConfirmation(
            "게시글 삭제 확인",
            $"[{Post.PostId}] \"{Post.Title}\" 게시글을 정말로 삭제하시겠습니까?");

        if (!confirm) return;

        try
        {
            IsLoading = true;
            var response = await _apiClient.DeletePostAsync(Post.PostId);
            if (response.Success)
            {
                _windowService.ShowMessage("성공", "게시글이 삭제되었습니다.");
                CloseAction?.Invoke(true);
            }
            else
            {
                _windowService.ShowMessage("오류", response.Message ?? "게시글 삭제에 실패했습니다.");
            }
        }
        catch (Exception ex)
        {
            _windowService.ShowMessage("시스템 오류", $"삭제 중 오류: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void Close()
    {
        CloseAction?.Invoke(false);
    }
}

