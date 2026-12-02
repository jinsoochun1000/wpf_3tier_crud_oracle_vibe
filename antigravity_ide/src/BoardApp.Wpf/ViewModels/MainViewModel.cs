using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BoardApp.Shared.Dtos;
using BoardApp.Client.Services;

namespace BoardApp.Client.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IApiClientService _apiClient;
    private readonly IAuthContext _authContext;
    private readonly IWindowService _windowService;

    [ObservableProperty]
    private UserDto? _currentUser;

    [ObservableProperty]
    private string _searchKeyword = string.Empty;

    [ObservableProperty]
    private ObservableCollection<PostDto> _posts = new();

    [ObservableProperty]
    private ObservableCollection<PostDto> _filteredPosts = new();

    [ObservableProperty]
    private PostDto? _selectedPost;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = "준비";

    [ObservableProperty]
    private string _lastRefreshedText = string.Empty;

    public MainViewModel(
        IApiClientService apiClient,
        IAuthContext authContext,
        IWindowService windowService)
    {
        _apiClient = apiClient;
        _authContext = authContext;
        _windowService = windowService;

        CurrentUser = _authContext.CurrentUser;
    }

    public async Task InitializeAsync()
    {
        CurrentUser = _authContext.CurrentUser;
        await LoadPostsAsync();
    }

    partial void OnSearchKeywordChanged(string value)
    {
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        if (string.IsNullOrWhiteSpace(SearchKeyword))
        {
            FilteredPosts = new ObservableCollection<PostDto>(Posts);
            return;
        }

        var keyword = SearchKeyword.Trim().ToLowerInvariant();
        var filtered = Posts.Where(p =>
            (!string.IsNullOrEmpty(p.Title) && p.Title.ToLowerInvariant().Contains(keyword)) ||
            (!string.IsNullOrEmpty(p.AuthorName) && p.AuthorName.ToLowerInvariant().Contains(keyword)) ||
            (!string.IsNullOrEmpty(p.Content) && p.Content.ToLowerInvariant().Contains(keyword)) ||
            p.PostId.ToString().Contains(keyword)
        );

        FilteredPosts = new ObservableCollection<PostDto>(filtered);
    }

    [RelayCommand]
    public async Task LoadPostsAsync()
    {
        try
        {
            IsLoading = true;
            StatusMessage = "게시글 목록을 불러오는 중...";

            var response = await _apiClient.GetPostsAsync();
            if (response.Success && response.Data != null)
            {
                Posts = new ObservableCollection<PostDto>(response.Data);
                ApplyFilter();
                StatusMessage = $"총 {Posts.Count}건의 게시글을 성공적으로 불러왔습니다.";
                LastRefreshedText = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                StatusMessage = response.Message ?? "게시글 목록을 불러오지 못했습니다.";
                _windowService.ShowMessage("오류", StatusMessage);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"조회 오류: {ex.Message}";
            _windowService.ShowMessage("시스템 오류", StatusMessage);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task CreatePostAsync()
    {
        var result = _windowService.ShowCreatePostDialog();
        if (result == true)
        {
            await LoadPostsAsync();
        }
    }

    [RelayCommand]
    private async Task ViewDetailAsync(PostDto? post)
    {
        var target = post ?? SelectedPost;
        if (target == null)
        {
            _windowService.ShowMessage("알림", "조회할 게시글을 선택해주세요.");
            return;
        }

        // Fetch fresh detail with view count increment
        var detailRes = await _apiClient.GetPostByIdAsync(target.PostId);
        if (detailRes.Success && detailRes.Data != null)
        {
            target = detailRes.Data;
        }

        var dialogResult = _windowService.ShowDetailPostDialog(target);
        if (dialogResult == true)
        {
            await LoadPostsAsync();
        }
    }

    [RelayCommand]
    private async Task EditPostAsync(PostDto? post)
    {
        var target = post ?? SelectedPost;
        if (target == null)
        {
            _windowService.ShowMessage("알림", "수정할 게시글을 선택해주세요.");
            return;
        }

        // Fetch fresh detail
        var detailRes = await _apiClient.GetPostByIdAsync(target.PostId);
        if (detailRes.Success && detailRes.Data != null)
        {
            target = detailRes.Data;
        }

        var dialogResult = _windowService.ShowEditPostDialog(target);
        if (dialogResult == true)
        {
            await LoadPostsAsync();
        }
    }

    [RelayCommand]
    private async Task DeletePostAsync(PostDto? post)
    {
        var target = post ?? SelectedPost;
        if (target == null)
        {
            _windowService.ShowMessage("알림", "삭제할 게시글을 선택해주세요.");
            return;
        }

        bool confirm = _windowService.ShowConfirmation(
            "게시글 삭제 확인",
            $"[{target.PostId}] \"{target.Title}\" 게시글을 정말로 삭제하시겠습니까?");

        if (!confirm) return;

        try
        {
            IsLoading = true;
            var response = await _apiClient.DeletePostAsync(target.PostId);
            if (response.Success)
            {
                _windowService.ShowMessage("성공", "게시글이 삭제되었습니다.");
                await LoadPostsAsync();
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
    private void Logout()
    {
        bool confirm = _windowService.ShowConfirmation("로그아웃", "로그아웃하시겠습니까?");
        if (confirm)
        {
            _authContext.Clear();
            _windowService.ShowLoginWindow();
        }
    }
}

