using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public class UserBookService : IUserBookService
    {
        private readonly IServiceProvider _sp;
        public UserBookService(IServiceProvider sp) => _sp = sp;
        private AppDbContext Db() => _sp.GetRequiredService<AppDbContext>();

        public async Task<List<UserBook>> GetUserListAsync(int userId,
            BookListStatus status, string search = null,
            string sortBy = "name", List<int> genreIds = null)
        {
            using var db = Db();
            var query = db.UserBooks
                .Include(ub => ub.Book).ThenInclude(b => b.Author)
                .Include(ub => ub.Book).ThenInclude(b => b.BookGenres)
                    .ThenInclude(bg => bg.Genre)
                .Include(ub => ub.Book).ThenInclude(b => b.Reviews)
                .Where(ub => ub.UserId == userId && ub.Status == status);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                query = query.Where(ub =>
                    ub.Book.Title.ToLower().Contains(s) ||
                    ub.Book.Author.FullName.ToLower().Contains(s));
            }

            if (genreIds != null && genreIds.Count > 0)
                query = query.Where(ub =>
                    ub.Book.BookGenres.Any(bg => genreIds.Contains(bg.GenreId)));

            return sortBy == "rating"
                ? await query.OrderByDescending(ub =>
                      ub.Book.Reviews.Any()
                          ? ub.Book.Reviews.Average(r => r.Rating) : 0)
                      .ToListAsync()
                : await query.OrderBy(ub => ub.Book.Title).ToListAsync();
        }

        public async Task<bool> AddToListAsync(int userId, int bookId,
                                                BookListStatus status)
        {
            using var db = Db();
            if (await db.UserBooks.AnyAsync(
                    ub => ub.UserId == userId && ub.BookId == bookId))
                return false;
            db.UserBooks.Add(new UserBook
                { UserId = userId, BookId = bookId, Status = status });
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MoveToListAsync(int userId, int bookId,
                                                  BookListStatus status)
        {
            using var db = Db();
            var ub = await db.UserBooks.FirstOrDefaultAsync(
                u => u.UserId == userId && u.BookId == bookId);
            if (ub == null) return false;
            ub.Status = status;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFromListAsync(int userId, int bookId)
        {
            using var db = Db();
            var ub = await db.UserBooks.FirstOrDefaultAsync(
                u => u.UserId == userId && u.BookId == bookId);
            if (ub == null) return false;
            db.UserBooks.Remove(ub);
            await db.SaveChangesAsync();
            return true;
        }
    }
}
