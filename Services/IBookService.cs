using System.Collections.Generic;
using System.Threading.Tasks;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public interface IBookService
    {
        Task<List<Book>> GetCatalogAsync(string search = null, string sortBy = "name",
                                         List<int> genreIds = null);
        Task<Book> GetBookByIdAsync(int id);
        Task<List<Book>> GetAuthorBooksAsync(int authorId);
        Task<Book> CreateBookAsync(Book book, List<int> genreIds);
        Task<Book> UpdateBookAsync(Book book, List<int> genreIds);
        Task<bool> FreezeBookAsync(int bookId, string reason);
        Task<bool> UnfreezeBookAsync(int bookId);
        Task<bool> AppealBookFreezeAsync(int bookId, string text);
    }
}
