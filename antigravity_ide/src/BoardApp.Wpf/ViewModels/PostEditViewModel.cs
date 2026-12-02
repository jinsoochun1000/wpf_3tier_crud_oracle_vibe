using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BoardApp.Shared.Dtos;
using BoardApp.Client.Services;

namespace BoardApp.Client.ViewModels;

public partial class PostEditViewModel : ObservableObject
{
    private readonly IApiClientService _apiClient;
    private readonly IWindowService _windowService;

    [ObservableProperty]
    private long _postId;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public Action<bool?>? CloseAction { get; set; }

    public PostEditViewModel(
        IApiClientService apiClient,
        IWindowService windowService)
    {
        _apiClient = apiClient;
        _windowService = windowService;
    }

    public void LoadPost(PostDto post)
    {
        PostId = post.PostId;
        Title = post.Title;
        Content = post.Content;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Title))
        {
            ErrorMessage = "제목을 입력해주세요.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Content))
        {
            ErrorMessage = "내용을 입력해주세요.";
            return;
        }

        try
        {
            IsLoading = true;
            var request = new UpdatePostDto
            {
                Title = Title.Trim(),
                Content = Content
            };

            var response = await _apiClient.UpdatePostAsync(PostId, request);
            if (response.Success)
            {
                _windowService.ShowMessage("성공", "게시글이 성공적으로 수정되었습니다.");
                CloseAction?.Invoke(true);
            }
            else
            {
                ErrorMessage = response.Message ?? "게시글 수정에 실패했습니다.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"수정 오류: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseAction?.Invoke(false);
    }
}

