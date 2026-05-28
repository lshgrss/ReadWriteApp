using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.Views
{
    public partial class BookPage : Page
    {
        private readonly IUserService _userService;
        private readonly IBookService _bookService;
        private readonly IReviewService _reviewService;
        private readonly IComplaintService _complaintService;
        private readonly IUserBookService _userBookService;
        private Book _book;
        private readonly int _bookId;

        public BookPage(int bookId, IUserService userService)
        {
            InitializeComponent();
            _bookId = bookId;
            _userService = userService;
            _bookService = App.Resolve<IBookService>();
            _reviewService = App.Resolve<IReviewService>();
            _complaintService = App.Resolve<IComplaintService>();
            _userBookService = App.Resolve<IUserBookService>();
            LoadBook();
        }

        private async void LoadBook()
        {
            _book = await _bookService.GetBookByIdAsync(_bookId);
            if (_book == null) return;

            tbTitle.Text = _book.Title;
            tbAuthor.Text = $"Автор: {_book.Author?.FullName}";
            tbGenres.Text = "Жанры: " + string.Join(", ", _book.BookGenres?.Select(bg => bg.Genre.Name) ?? []);
            tbDescription.Text = _book.Description;
            tbText.Text = _book.TextContent;
            imgCover.Source = string.IsNullOrEmpty(_book.CoverPath) ? null
                : new System.Windows.Media.Imaging.BitmapImage(new System.Uri(_book.CoverPath));

            // Кнопка заморозки — только для администратора
            if (_userService.CurrentUser?.Role == UserRole.Admin)
                btnFreezeBook.Visibility = Visibility.Visible;

            var reviews = await _reviewService.GetBookReviewsAsync(_bookId);
            icReviews.ItemsSource = reviews;
        }

        private void btnAddToList_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new AddToListDialog(_bookId, _userService, App.Resolve<IUserBookService>());
            dlg.ShowDialog();
        }

        private void btnComplainBook_Click(object sender, RoutedEventArgs e) =>
            ShowComplaintDialog(bookId: _bookId);

        private void btnComplainAuthor_Click(object sender, RoutedEventArgs e) =>
            ShowComplaintDialog(targetUserId: _book?.AuthorId);

        private void btnComplainReview_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int reviewId)
                ShowComplaintDialog(reviewId: reviewId);
        }

        private async void btnFreezeBook_Click(object sender, RoutedEventArgs e)
        {
            var reason = Microsoft.VisualBasic.Interaction.InputBox(
                "Укажите причину заморозки:", "Заморозка книги");
            if (!string.IsNullOrWhiteSpace(reason))
            {
                await _bookService.FreezeBookAsync(_bookId, reason);
                MessageBox.Show("Книга заморожена.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
        }

        private async void btnFreezeReview_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int reviewId)
            {
                await _reviewService.FreezeReviewAsync(reviewId, "Заморожено администратором");
                LoadBook();
            }
        }

        private async void btnAddReview_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReviewText.Text)) return;
            var rating = int.Parse(((ComboBoxItem)cbRating.SelectedItem).Content.ToString()!);
            await _reviewService.AddReviewAsync(
                _bookId, _userService.CurrentUser!.Id, rating, txtReviewText.Text);
            txtReviewText.Text = "";
            LoadBook();
        }

        private async void ShowComplaintDialog(int? bookId = null,
            int? reviewId = null, int? targetUserId = null)
        {
            var reason = Microsoft.VisualBasic.Interaction.InputBox(
                "Укажите причину жалобы:", "Жалоба");
            if (!string.IsNullOrWhiteSpace(reason))
                await _complaintService.FileComplaintAsync(
                    _userService.CurrentUser!.Id, reason,
                    bookId, reviewId, targetUserId);
        }
    }
}
