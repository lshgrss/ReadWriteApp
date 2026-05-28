using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.Views
{
    public partial class BookListsPage : Page
    {
        private BookListStatus _currentStatus = BookListStatus.Reading;

        // Получаем сервис лениво — только при первом обращении
        private IUserBookService UserBookService =>
            App.Resolve<IUserBookService>();

        public BookListsPage(IUserService userService)
        {
            InitializeComponent();
            Loaded += async (s, e) => await LoadBooks();
        }

        private async Task LoadBooks()
        {
            var user = AppState.CurrentUser;
            if (user == null) return;

            var sortBy = cbSort?.SelectedIndex == 1 ? "rating" : "name";
            var books = await UserBookService.GetUserListAsync(
                user.Id,
                _currentStatus,
                txtSearch?.Text ?? "",
                sortBy);
            icBooks.ItemsSource = books;
        }

        private void btnTab_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag)
            {
                _currentStatus = (BookListStatus)int.Parse(tag);
                _ = LoadBooks();
            }
        }

        private void txtSearch_TextChanged(object s, TextChangedEventArgs e) =>
            _ = LoadBooks();

        private void cbSort_SelectionChanged(object s, SelectionChangedEventArgs e) =>
            _ = LoadBooks();

        private async void cbMoveList_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            var user = AppState.CurrentUser;
            if (user == null) return;

            if (sender is ComboBox cb &&
                cb.Tag is int bookId &&
                cb.SelectedItem is ComboBoxItem item &&
                item.Tag is string statusTag)
            {
                var newStatus = (BookListStatus)int.Parse(statusTag);
                await UserBookService.MoveToListAsync(user.Id, bookId, newStatus);
                await LoadBooks();
            }
        }
    }
}
