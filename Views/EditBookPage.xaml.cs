using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Data;
using ReadWriteApp.Models;
using ReadWriteApp.Services;
using Microsoft.EntityFrameworkCore;

namespace ReadWriteApp.Views
{
    public partial class EditBookPage : Page
    {
        private readonly IUserService _userService;
        private readonly IBookService _bookService;
        private readonly int? _bookId;
        private Book? _existingBook;

        public EditBookPage(int? bookId, IUserService userService)
        {
            InitializeComponent();
            _bookId = bookId;
            _userService = userService;
            _bookService = App.Resolve<IBookService>();
            LoadGenresAndBook();
        }

        private async void LoadGenresAndBook()
        {
            var genres = await App.Resolve<AppDbContext>().Genres.ToListAsync();
            lbGenres.ItemsSource = genres;
            lbGenres.DisplayMemberPath = "Name";

            if (_bookId.HasValue)
            {
                tbPageTitle.Text = "Редактировать книгу";
                _existingBook = await _bookService.GetBookByIdAsync(_bookId.Value);
                if (_existingBook != null)
                {
                    txtTitle.Text       = _existingBook.Title;
                    txtDescription.Text = _existingBook.Description;
                    txtContent.Text     = _existingBook.TextContent;

                    var bookGenreIds = _existingBook.BookGenres?.Select(bg => bg.GenreId).ToHashSet();
                    foreach (Genre g in lbGenres.Items)
                        if (bookGenreIds?.Contains(g.Id) == true)
                            lbGenres.SelectedItems.Add(g);
                }
            }
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги.");
                return;
            }

            var genreIds = lbGenres.SelectedItems.Cast<Genre>().Select(g => g.Id).ToList();

            if (_existingBook != null)
            {
                _existingBook.Title       = txtTitle.Text.Trim();
                _existingBook.Description = txtDescription.Text.Trim();
                _existingBook.TextContent = txtContent.Text.Trim();
                await _bookService.UpdateBookAsync(_existingBook, genreIds);
            }
            else
            {
                var book = new Book
                {
                    Title       = txtTitle.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    TextContent = txtContent.Text.Trim(),
                    AuthorId    = _userService.CurrentUser!.Id
                };
                await _bookService.CreateBookAsync(book, genreIds);
            }

            MessageBox.Show("Книга сохранена!", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService.GoBack();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) =>
            NavigationService.GoBack();
    }
}
