using System.Windows;
using ReadWriteApp.Models;
using ReadWriteApp.Services;
using ReadWriteApp.Views;

namespace ReadWriteApp.Views
{
    public partial class MainWindow : Window
    {
        private readonly IUserService _userService;

        public MainWindow(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
            UpdateSidebarVisibility();
            MainFrame.Navigate(new CatalogPage(_userService));
        }

        private void UpdateSidebarVisibility()
        {
            var user = _userService.CurrentUser;
            if (user == null) return;

            btnAuthor.Visibility = user.Role is UserRole.Author or UserRole.Admin
                ? Visibility.Visible : Visibility.Collapsed;

            btnAdmin.Visibility = user.Role == UserRole.Admin
                ? Visibility.Visible : Visibility.Collapsed;

            btnFreeze.Visibility = user.FreezeStatus == FreezeStatus.Frozen
                ? Visibility.Visible : Visibility.Collapsed;
        }

        private void btnCatalog_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new CatalogPage(_userService));

        private void btnLists_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new BookListsPage(_userService));

        private void btnAuthor_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new AuthorPage(_userService));

        private void btnAdmin_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new AdminPage(_userService));

        private void btnFreeze_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new ProfilePage(_userService));

        private void btnProfile_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new ProfilePage(_userService));
    }
}
