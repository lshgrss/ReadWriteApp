using System.Collections.Generic;
using System.Threading.Tasks;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public interface IUserBookService
    {
        Task<List<UserBook>> GetUserListAsync(int userId, BookListStatus status,
                                               string search = null, string sortBy = "name",
                                               List<int> genreIds = null);
        Task<bool> AddToListAsync(int userId, int bookId, BookListStatus status);
        Task<bool> MoveToListAsync(int userId, int bookId, BookListStatus status);
        Task<bool> RemoveFromListAsync(int userId, int bookId);
    }
}
