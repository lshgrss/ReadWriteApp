using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.Views
{
    public partial class ProfilePage : Page
    {
        private IReviewService ReviewService => App.Resolve<IReviewService>();
        private IUserService UserService => App.Resolve<IUserService>();

        public ProfilePage(IUserService userService)
        {
            InitializeComponent();
            Loaded += async (s, e) => await LoadProfile();
        }

        private async Task LoadProfile()
        {
            var user = AppState.CurrentUser;
            if (user == null) return;

            tbFullName.Text = user.FullName;
            tbLogin.Text    = user.Login;
            tbEmail.Text    = user.Email;
            tbRole.Text = user.Role switch
            {
                UserRole.Admin  => "Администратор",
                UserRole.Author => "Автор",
                _               => "Читатель"
            };

            if (user.FreezeStatus == FreezeStatus.Frozen)
            {
                pnlFrozen.Visibility = Visibility.Visible;
                tbFreezeReason.Text  = $"Причина: {user.FreezeReason}";
            }

            if (user.Role != UserRole.Reader)
                btnAuthorRequest.Visibility = Visibility.Collapsed;

            var reviews = await ReviewService.GetUserReviewsAsync(user.Id);
            icReviews.ItemsSource = reviews;
        }

        private async void btnAuthorRequest_Click(object sender, RoutedEventArgs e)
        {
            var ok = await UserService.SubmitAuthorRequestAsync();
            MessageBox.Show(ok
                ? "Заявка отправлена! Ожидайте решения администратора."
                : "Заявка уже отправлена ранее.",
                "Заявка на роль Автора",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void btnAppeal_Click(object sender, RoutedEventArgs e)
        {
            var text = Microsoft.VisualBasic.Interaction.InputBox(
                "Опишите причину оспаривания:", "Апелляция");
            if (!string.IsNullOrWhiteSpace(text))
            {
                await UserService.AppealFreezeAsync(text);
                MessageBox.Show("Апелляция отправлена.",
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
