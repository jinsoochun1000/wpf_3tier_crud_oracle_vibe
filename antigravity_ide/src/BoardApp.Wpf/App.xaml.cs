using System.Windows;
using BoardApp.Client.Services;
using BoardApp.Client.ViewModels;
using BoardApp.Client.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BoardApp.Client;

public partial class App : Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // HTTP Client Factory
                services.AddHttpClient("BoardApiClient", client =>
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

                // Services
                services.AddSingleton<IAuthContext, AuthContext>();
                services.AddSingleton<IApiClientService, ApiClientService>();
                services.AddSingleton<IWindowService, WindowService>();

                // ViewModels
                services.AddTransient<LoginViewModel>();
                services.AddTransient<MainViewModel>();
                services.AddTransient<PostCreateViewModel>();
                services.AddTransient<PostDetailViewModel>();
                services.AddTransient<PostEditViewModel>();

                // Windows
                services.AddTransient<LoginWindow>();
                services.AddTransient<MainWindow>();
            })
            .Build();

        await _host.StartAsync();

        // 1. Requirement: Login window opens first
        var loginWindow = _host.Services.GetRequiredService<LoginWindow>();
        MainWindow = loginWindow;
        loginWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host != null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
        base.OnExit(e);
    }
}

