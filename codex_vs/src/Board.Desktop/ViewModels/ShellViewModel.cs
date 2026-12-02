using Board.Desktop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Configuration;

namespace Board.Desktop.ViewModels;

public partial class ShellViewModel : ObservableObject
{
    private readonly BoardApiClient _api;
    private readonly SessionState _session;
    private readonly IDialogService _dialogs;
    private readonly IConfiguration _config;
    [ObservableProperty] private ObservableObject _current = null!;
    public ShellViewModel(BoardApiClient api, SessionState session, IDialogService dialogs, IConfiguration config)
    {
        _api = api; _session = session; _dialogs = dialogs; _config = config;
        ShowLogin();
    }
    public bool CanClose() => Current is not BoardViewModel board || board.ConfirmDiscard();
    private void ShowLogin(string message = "")
    {
        _session.Clear();
        Current = new LoginViewModel(_api, _config, ShowBoard) { Status = message };
    }
    private async Task ShowBoard()
    {
        var board = new BoardViewModel(_api, _session, _dialogs, ShowLogin);
        Current = board;
        await board.RefreshCommand.ExecuteAsync(null);
    }
}
