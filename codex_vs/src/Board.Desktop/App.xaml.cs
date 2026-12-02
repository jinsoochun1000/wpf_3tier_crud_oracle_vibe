using System.Windows;
using Board.Desktop.Services;
using Board.Desktop.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Board.Desktop;

public partial class App : Application
{
    private IHost? _host;
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { ContentRootPath = AppContext.BaseDirectory });
            builder.Configuration.AddJsonFile("appsettings.json", false).AddJsonFile("appsettings.Local.json", true).AddEnvironmentVariables();
            builder.Services.AddSingleton<SessionState>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddHttpClient<BoardApiClient>(client =>
            {
                var url = new Uri(builder.Configuration["Api:BaseUrl"] ?? "https://localhost:7240/");
                if (url.Scheme != Uri.UriSchemeHttps) throw new InvalidOperationException("API 주소는 HTTPS여야 합니다.");
                client.BaseAddress = url;
                client.Timeout = TimeSpan.FromSeconds(30);
            });
            builder.Services.AddSingleton<ShellViewModel>();
            _host = builder.Build();
            await _host.StartAsync();
            MainWindow = new MainWindow { DataContext = _host.Services.GetRequiredService<ShellViewModel>() };
            MainWindow.Show();
        }
        catch (Exception)
        {
            MessageBox.Show("앱을 시작하지 못했습니다. 설정 파일과 API 주소를 확인하세요.", "시작 오류");
            Shutdown(1);
        }
    }
    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }
}
