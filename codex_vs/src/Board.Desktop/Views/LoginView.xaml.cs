using System.Windows;
using System.Windows.Controls;
using Board.Desktop.ViewModels;
namespace Board.Desktop.Views;
public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
        Loaded += (_, _) => { if (DataContext is LoginViewModel vm) PasswordInput.Password = vm.Password; };
    }
    // PasswordBox는 Password 바인딩을 지원하지 않아 뷰 입력 전달만 수행한다.
    private void OnPasswordChanged(object sender, RoutedEventArgs e)
    { if (DataContext is LoginViewModel vm) vm.Password = PasswordInput.Password; }
}
