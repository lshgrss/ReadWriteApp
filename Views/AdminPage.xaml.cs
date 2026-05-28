using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;

namespace ReadWriteApp.Views
{
    public partial class AdminPage : Page
    {
        private IComplaintService ComplaintService => App.Resolve<IComplaintService>();

        public AdminPage(IUserService userService)
        {
            InitializeComponent();
            Loaded += async (s, e) => await LoadAll();
        }

        private async Task LoadAll()
        {
            icComplaints.ItemsSource =
                await ComplaintService.GetPendingComplaintsAsync();
            icAuthorRequests.ItemsSource =
                await ComplaintService.GetPendingAuthorRequestsAsync();
        }

        private void btnSection_Click(object sender, RoutedEventArgs e) =>
            _ = LoadAll();

        private async void btnApproveComplaint_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int id)
            {
                await ComplaintService.ResolveComplaintAsync(id, true);
                await LoadAll();
            }
        }

        private async void btnRejectComplaint_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int id)
            {
                await ComplaintService.ResolveComplaintAsync(id, false);
                await LoadAll();
            }
        }

        private async void btnApproveAuthor_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int id)
            {
                await ComplaintService.ResolveAuthorRequestAsync(id, true);
                await LoadAll();
            }
        }

        private async void btnRejectAuthor_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is int id)
            {
                await ComplaintService.ResolveAuthorRequestAsync(id, false);
                await LoadAll();
            }
        }
    }
}
