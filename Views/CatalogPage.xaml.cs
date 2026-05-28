using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.Views
{
    public partial class CatalogPage : Page
    {
        private IBookService BookService => App.Resolve<IBookService>();
        private IUserBookService UserBookService => App.Resolve<IUserBookService>();

        public CatalogPage(IUserService userService)
        {
            InitializeComponent();
            Loaded += async (s, e) =>
            {
                await LoadGenres();
                await LoadBooks();
            };
        }

        private async Task LoadGenres()
        {
            var db = App.Resolve<ReadWriteApp.Data.AppDbContext>();
            var genres = await Microsoft.EntityFrameworkCore
                .EntityFrameworkQueryableExtensions.ToListAsync(db.Genres);
            lbGenres.ItemsSource = genres;
            lbGenres.DisplayMemberPath = "Name";
        }

        private async Task LoadBooks()
        {
            if (lbGenres == null) return;
            var selectedGenres = lbGenres.SelectedItems
                .Cast<Genre>().Select(g => g.Id).ToList();
            var sortBy = cbSort?.SelectedIndex == 1 ? "rating" : "name";
            var books = await BookService.GetCatalogAsync(
                txtSearch?.Text ?? "", sortBy,
                selectedGenres.Count > 0 ? selectedGenres : null);
            icBooks.ItemsSource = books;
        }

        private void txtSearch_TextChanged(object s, TextChangedEventArgs e) =>
            _ = LoadBooks();
        private void cbSort_SelectionChanged(object s, SelectionChangedEventArgs e) =>
            _ = LoadBooks();
        private void lbGenres_SelectionChanged(object s, SelectionChangedEventArgs e) =>
            _ = LoadBooks();

        private void BookCard_Click(object sender, MouseButtonEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is Book book)
                NavigationService.Navigate(
                    new BookPage(book.Id, App.Resolve<IUserService>()));
        }

        private void AddToList_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int bookId)
            {
                var dlg = new AddToListDialog(bookId,
                    App.Resolve<IUserService>(), App.Resolve<IUserBookService>());
                dlg.ShowDialog();
            }
        }
    }
}
