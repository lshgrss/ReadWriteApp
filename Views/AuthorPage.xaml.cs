using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;

namespace ReadWriteApp.Views
{
    public partial class AuthorPage : Page
    {
        private IBookService BookService => App.Resolve<IBookService>();

        public AuthorPage(IUserService userService)
        {
            InitializeComponent();
            Loaded += async (s, e) => await LoadBooks();
        }

        private async Task LoadBooks()
        {
            var user = AppState.CurrentUser;
            if (user == null) return;
            var books = await BookService.GetAuthorBooksAsync(user.Id);
            icBooks.ItemsSource = books.Select(BookViewModel.From).ToList();
        }

        private void btnAddBook_Click(object sender, RoutedEventArgs e) =>
            NavigationService.Navigate(
                new EditBookPage(null, App.Resolve<IUserService>()));

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int bookId)
                NavigationService.Navigate(
                    new EditBookPage(bookId, App.Resolve<IUserService>()));
        }

        private async void btnAppeal_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int bookId)
            {
                var text = Microsoft.VisualBasic.Interaction.InputBox(
                    "Опишите причину оспаривания:", "Апелляция");
                if (!string.IsNullOrWhiteSpace(text))
                {
                    await BookService.AppealBookFreezeAsync(bookId, text);
                    MessageBox.Show("Апелляция отправлена.", "Готово",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}
