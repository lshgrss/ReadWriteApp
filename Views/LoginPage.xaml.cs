using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;

namespace ReadWriteApp.Views
{
    public partial class LoginPage : Page
    {
        private readonly IUserService _userService;

        public LoginPage(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            tbError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(pbPassword.Password))
            {
                tbError.Text = "Заполните все поля";
                tbError.Visibility = Visibility.Visible;
                return;
            }

            var ok = await _userService.SignInAsync(txtLogin.Text.Trim(),
                                                     pbPassword.Password);
            if (!ok)
            {
                tbError.Text = "Неверный логин или пароль";
                tbError.Visibility = Visibility.Visible;
                return;
            }

            // Передаём тот же экземпляр _userService в MainWindow
            var main = new MainWindow(_userService);
            main.Show();
            Window.GetWindow(this)?.Close();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e) =>
            NavigationService.Navigate(new RegisterPage(_userService));
    }
}
