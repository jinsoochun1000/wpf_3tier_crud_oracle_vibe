using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BoardApp.Shared.Dtos;
using BoardApp.Client.Services;

namespace BoardApp.Client.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IApiClientService _apiClient;
    private readonly IAuthContext _authContext;
    private readonly IWindowService _windowService;

    [ObservableProperty]
    private string _username = "stk6";

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _apiBaseUrl = "http://localhost:5171";

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    public LoginViewModel(
        IApiClientService apiClient,
        IAuthContext authContext,
        IWindowService windowService)
    {
        _apiClient = apiClient;
        _authContext = authContext;
        _windowService = windowService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        HasError = false;

        if (string.IsNullOrWhiteSpace(Username))
        {
            ErrorMessage = "아이디를 입력해주세요.";
            HasError = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "비밀번호를 입력해주세요.";
            HasError = true;
            return;
        }

        try
        {
            IsLoading = true;
            _apiClient.BaseUrl = ApiBaseUrl;

            var request = new LoginRequestDto
            {
                Username = Username.Trim(),
                Password = Password
            };

            var response = await _apiClient.LoginAsync(request);
            if (!response.Success || response.Data == null)
            {
                ErrorMessage = response.Message ?? "로그인에 실패했습니다.";
                HasError = true;
                return;
            }

            _authContext.SetUser(response.Data);
            _windowService.ShowMainWindow();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"로그인 처리 중 예외 발생: {ex.Message}";
            HasError = true;
        }
        finally
        {
            IsLoading = false;
        }
    }
}

