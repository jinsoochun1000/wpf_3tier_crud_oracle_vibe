using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BoardApp.Shared.Dtos;
using BoardApp.Client.Services;

namespace BoardApp.Client.ViewModels;

public partial class PostCreateViewModel : ObservableObject
{
    private readonly IApiClientService _apiClient;
    private readonly IAuthContext _authContext;
    private readonly IWindowService _windowService;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public Action<bool?>? CloseAction { get; set; }

    public PostCreateViewModel(
        IApiClientService apiClient,
        IAuthContext authContext,
        IWindowService windowService)
    {
        _apiClient = apiClient;
        _authContext = authContext;
        _windowService = windowService;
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

        var currentUser = _authContext.CurrentUser;
        if (currentUser == null)
        {
            ErrorMessage = "로그인 세션이 만료되었습니다.";
            return;
        }

        try
        {
            IsLoading = true;
            var request = new CreatePostDto
            {
                Title = Title.Trim(),
                Content = Content,
                UserId = currentUser.UserId
            };

            var response = await _apiClient.CreatePostAsync(request);
            if (response.Success)
            {
                _windowService.ShowMessage("성공", "게시글이 성공적으로 등록되었습니다.");
                CloseAction?.Invoke(true);
            }
            else
            {
                ErrorMessage = response.Message ?? "게시글 등록에 실패했습니다.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"등록 오류: {ex.Message}";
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

