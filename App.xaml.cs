using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReadWriteApp.Data;
using ReadWriteApp.Services;
using ReadWriteApp.Views;

namespace ReadWriteApp
{
    public partial class App : Application
    {
        private static System.IServiceProvider _sp = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            services.AddDbContext<AppDbContext>(o =>
                o.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=ReadWriteApp;Trusted_Connection=True;TrustServerCertificate=True;"),
                ServiceLifetime.Transient);

            services.AddSingleton<IUserService>(p => new UserService(p));
            services.AddSingleton<IBookService>(p => new BookServiceV2(p));
            services.AddSingleton<IReviewService>(p => new ReviewService(p));
            services.AddSingleton<IUserBookService>(p => new UserBookService(p));
            services.AddSingleton<IComplaintService>(p => new ComplaintService(p));

            _sp = services.BuildServiceProvider();

            using (var scope = _sp.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();
                TestData.Initialize(db);
            }

            var startWindow = new Window
            {
                Title = "Читай, Пиши и не спиши",
                Width = 500, Height = 550,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Content = new System.Windows.Controls.Frame
                {
                    NavigationUIVisibility = System.Windows.Navigation.NavigationUIVisibility.Hidden,
                    Content = new LoginPage(Resolve<IUserService>())
                }
            };
            startWindow.Show();
        }

        public static T Resolve<T>() where T : notnull => _sp.GetRequiredService<T>();
    }
}
