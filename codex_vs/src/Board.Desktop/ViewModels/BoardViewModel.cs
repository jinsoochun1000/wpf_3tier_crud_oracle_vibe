using System.Collections.ObjectModel;
using System.Net;
using System.Net.Http;
using System.Text;
using Board.Contracts;
using Board.Desktop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Board.Desktop.ViewModels;

public partial class BoardViewModel : ObservableObject
{
    private readonly BoardApiClient _api;
    private readonly SessionState _session;
    private readonly IDialogService _dialogs;
    private readonly Action<string> _logout;
    private PostDetail? _opened;
    [ObservableProperty] private ObservableCollection<PostSummary> _posts = [];
    [ObservableProperty] private PostSummary? _selectedPost;
    [ObservableProperty] private string _title = "";
    [ObservableProperty] private string _content = "";
    [ObservableProperty] private string _status = "";
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(Ready))] private bool _isBusy;
    [ObservableProperty] private bool _canEdit = true;
    [ObservableProperty] private bool _canDelete;
    [ObservableProperty] private string _editorHeading = "새 게시글";
    [ObservableProperty] private string _postMeta = "제목과 내용을 작성한 뒤 저장하세요.";
    public bool Ready => !IsBusy;
    public string Username => _session.User?.Username ?? "";
    public int TitleBytes => Encoding.UTF8.GetByteCount(Title.Trim());
    public bool IsDirty => Title != (_opened?.Title ?? "") || Content != (_opened?.Content ?? "");
    public BoardViewModel(BoardApiClient api, SessionState session, IDialogService dialogs, Action<string> logout)
    { _api = api; _session = session; _dialogs = dialogs; _logout = logout; }
    partial void OnTitleChanged(string value) => OnPropertyChanged(nameof(TitleBytes));
    public bool ConfirmDiscard() => !IsBusy && (!IsDirty || _dialogs.Confirm("저장하지 않은 변경 사항을 버리시겠습니까?"));
    private async Task RunAsync(Func<Task> work)
    {
        if (IsBusy) return;
        IsBusy = true;
        try { await work(); }
        catch (ApiException e) when (e.StatusCode == HttpStatusCode.Unauthorized)
        { _logout("세션이 만료되었습니다. 다시 로그인하세요."); }
        catch (ApiException e) { Status = e.Message; }
        catch (HttpRequestException) { Status = "API에 연결할 수 없습니다. 서버와 네트워크 상태를 확인하세요."; }
        catch (OperationCanceledException) { Status = "요청 시간이 초과되었거나 취소되었습니다."; }
        catch (Exception) { Status = "처리 중 오류가 발생했습니다. 새로고침 후 다시 시도하세요."; }
        finally { IsBusy = false; }
    }
    [RelayCommand]
    private async Task RefreshAsync(CancellationToken ct) => await RunAsync(async () =>
    {
        await ReloadListAsync(ct);
        Status = $"전체 {Posts.Count}개의 게시글을 불러왔습니다.";
    });
    private async Task ReloadListAsync(CancellationToken ct) => Posts = new(await _api.ListAsync(ct));
    [RelayCommand]
    private async Task OpenAsync(CancellationToken ct)
    {
        if (SelectedPost is null) { Status = "목록에서 게시글을 선택하세요."; return; }
        if (!ConfirmDiscard()) return;
        var id = SelectedPost.Id;
        await RunAsync(async () => { Load(await _api.GetAsync(id, ct)); Status = "게시글을 불러왔습니다."; });
    }
    private void Load(PostDetail post)
    {
        _opened = post; Title = post.Title; Content = post.Content;
        CanEdit = post.AuthorId == _session.User?.Id; CanDelete = CanEdit;
        EditorHeading = $"게시글 #{post.Id}";
        PostMeta = $"{post.Author} · 작성 {post.CreatedAt:yyyy-MM-dd HH:mm} · 수정 {post.UpdatedAt:yyyy-MM-dd HH:mm}";
        if (!CanEdit) PostMeta += " · 읽기 전용";
    }
    [RelayCommand]
    private void New()
    {
        if (!ConfirmDiscard()) return;
        ResetEditor(); Status = "새 게시글을 작성하세요.";
    }
    private void ResetEditor()
    {
        _opened = null; SelectedPost = null; Title = ""; Content = "";
        CanEdit = true; CanDelete = false; EditorHeading = "새 게시글";
        PostMeta = "제목과 내용을 작성한 뒤 저장하세요.";
    }
    [RelayCommand]
    private async Task SaveAsync(CancellationToken ct)
    {
        if (!CanEdit || IsBusy) return;
        if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Content)) { Status = "제목과 내용을 입력하세요."; return; }
        if (TitleBytes > 200) { Status = "제목은 UTF-8 기준 200바이트 이하여야 합니다."; return; }
        if (Content.Length > 100_000) { Status = "내용은 100,000자 이하여야 합니다."; return; }
        await RunAsync(async () =>
        {
            var saved = _opened is null
                ? await _api.CreateAsync(new(Title, Content), ct)
                : await _api.UpdateAsync(_opened.Id, new(Title, Content, _opened.UpdatedAt), ct);
            Load(saved);
            Status = "저장되었습니다.";
            // 저장 성공 후 목록 실패 시 중복 등록하지 않도록 먼저 편집 상태를 확정한다.
            await ReloadListAsync(ct);
        });
    }
    [RelayCommand]
    private async Task DeleteAsync(CancellationToken ct)
    {
        if (_opened is null || !CanDelete || IsBusy) return;
        if (!_dialogs.Confirm($"‘{_opened.Title}’ 게시글을 삭제하시겠습니까?\n삭제한 게시글은 복구할 수 없습니다.")) return;
        await RunAsync(async () =>
        {
            await _api.DeleteAsync(_opened.Id, _opened.UpdatedAt, ct);
            ResetEditor(); Status = "게시글을 삭제했습니다.";
            await ReloadListAsync(ct);
        });
    }
    [RelayCommand]
    private void Logout()
    {
        if (ConfirmDiscard()) _logout("");
    }
}
