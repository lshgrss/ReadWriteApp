using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public class UserService : IUserService
    {
        private readonly IServiceProvider _sp;
        public User? CurrentUser => AppState.CurrentUser;
        public UserService(IServiceProvider sp) => _sp = sp;
        private AppDbContext Db() => _sp.GetRequiredService<AppDbContext>();

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }

        public async Task<bool> SignInAsync(string login, string password)
        {
            using var db = Db();
            var hash = HashPassword(password);
            var user = await db.Users.FirstOrDefaultAsync(u => u.Login == login && u.PasswordHash == hash);
            if (user == null) return false;
            AppState.CurrentUser = user;
            return true;
        }

        public Task SignOutAsync()
        {
            AppState.CurrentUser = null;
            return Task.CompletedTask;
        }

        public async Task<bool> RegisterAsync(string login, string password, string fullName, string email)
        {
            using var db = Db();
            if (await db.Users.AnyAsync(u => u.Login == login)) return false;
            db.Users.Add(new User { Login = login, PasswordHash = HashPassword(password), FullName = fullName, Email = email, Role = UserRole.Reader });
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SubmitAuthorRequestAsync()
        {
            if (AppState.CurrentUser == null) return false;
            using var db = Db();
            if (await db.AuthorRequests.AnyAsync(r => r.UserId == AppState.CurrentUser.Id && r.Status == RequestStatus.Pending)) return false;
            db.AuthorRequests.Add(new AuthorRequest { UserId = AppState.CurrentUser.Id, Status = RequestStatus.Pending });
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AppealFreezeAsync(string appealText)
        {
            if (AppState.CurrentUser == null) return false;
            using var db = Db();
            db.AppealRequests.Add(new AppealRequest { UserId = AppState.CurrentUser.Id, AppealText = appealText, Status = RequestStatus.Pending });
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string newPassword)
        {
            using var db = Db();
            var user = await db.Users.FindAsync(userId);
            if (user == null) return false;
            user.PasswordHash = HashPassword(newPassword);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetRoleAsync(int userId, UserRole role)
        {
            using var db = Db();
            var user = await db.Users.FindAsync(userId);
            if (user == null) return false;
            user.Role = role;
            await db.SaveChangesAsync();
            return true;
        }
    }
}
