using System.Threading.Tasks;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public interface IUserService
    {
        User? CurrentUser { get; }
        Task<bool> SignInAsync(string login, string password);
        Task SignOutAsync();
        Task<bool> RegisterAsync(string login, string password,
                                  string fullName, string email);
        Task<bool> SubmitAuthorRequestAsync();
        Task<bool> AppealFreezeAsync(string appealText);
        Task<bool> ChangePasswordAsync(int userId, string newPassword);
        Task<bool> SetRoleAsync(int userId, UserRole role);
    }
}
