using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;

namespace ReadWriteApp.Views
{
    public partial class RegisterPage : Page
    {
        private readonly IUserService _userService;

        public RegisterPage(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        private async void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            tbError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(pbPassword.Password))
            {
                tbError.Text = "Заполните все поля";
                tbError.Visibility = Visibility.Visible;
                return;
            }

            if (pbPassword.Password != pbPasswordConfirm.Password)
            {
                tbError.Text = "Пароли не совпадают";
                tbError.Visibility = Visibility.Visible;
                return;
            }

            var ok = await _userService.RegisterAsync(
                txtLogin.Text.Trim(),
                pbPassword.Password,
                txtFullName.Text.Trim(),
                txtEmail.Text.Trim());

            if (!ok)
            {
                tbError.Text = "Пользователь с таким логином уже существует";
                tbError.Visibility = Visibility.Visible;
                return;
            }

            MessageBox.Show("Регистрация успешна! Теперь войдите в аккаунт.",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService.GoBack();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e) =>
            NavigationService.GoBack();
    }
}
