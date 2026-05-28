using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.Views
{
    public partial class AddToListDialog : Window
    {
        private readonly int _bookId;
        private readonly IUserService _userService;
        private readonly IUserBookService _userBookService;

        public AddToListDialog(int bookId, IUserService userService,
                               IUserBookService userBookService)
        {
            InitializeComponent();
            _bookId = bookId;
            _userService = userService;
            _userBookService = userBookService;
        }

        private async void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (cbList.SelectedItem is ComboBoxItem item && item.Tag is string tag)
            {
                var status = (BookListStatus)int.Parse(tag);
                var ok = await _userBookService.AddToListAsync(
                    _userService.CurrentUser!.Id, _bookId, status);

                MessageBox.Show(ok ? "Книга добавлена в список!" : "Книга уже в вашем списке.",
                    "Списки", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
