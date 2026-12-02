using System.Net.Http;
using Board.Contracts;
using Board.Desktop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;

namespace Board.Desktop.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly BoardApiClient _api;
    private readonly Func<Task> _onSuccess;
    [ObservableProperty] private string _username;
    [ObservableProperty] private string _password;
    [ObservableProperty] private string _status = "";
    [ObservableProperty] [NotifyPropertyChangedFor(nameof(Ready))] private bool _isBusy;
    public bool Ready => !IsBusy;
    public LoginViewModel(BoardApiClient api, IConfiguration config, Func<Task> onSuccess)
    {
        _api = api; _onSuccess = onSuccess;
        _username = config["DemoLogin:Username"] ?? "";
        _password = config["DemoLogin:Password"] ?? "";
    }
    [RelayCommand]
    private async Task LoginAsync(CancellationToken ct)
    {
        if (IsBusy) return;
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrEmpty(Password)) { Status = "아이디와 비밀번호를 입력하세요."; return; }
        IsBusy = true; Status = "로그인 중입니다…";
        try
        {
            await _api.LoginAsync(new LoginRequest(Username, Password), ct);
            Password = "";
            await _onSuccess();
        }
        catch (ApiException e) { Status = e.Message; }
        catch (HttpRequestException) { Status = "API에 연결할 수 없습니다. 서버 실행 상태와 HTTPS 인증서를 확인하세요."; }
        catch (OperationCanceledException) { Status = "요청 시간이 초과되었거나 취소되었습니다."; }
        catch (Exception) { Status = "로그인 처리 중 오류가 발생했습니다."; }
        finally { IsBusy = false; }
    }
}
