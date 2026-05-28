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
    public class BookServiceV2 : IBookService
    {
        private readonly IServiceProvider _sp;
        public BookServiceV2(IServiceProvider sp) => _sp = sp;
        private AppDbContext Db() => _sp.GetRequiredService<AppDbContext>();

        public async Task<List<Book>> GetCatalogAsync(string search = null, string sortBy = "name", List<int> genreIds = null)
        {
            using var db = Db();
            var query = db.Books
                .Include(b => b.Author)
                .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
                .Include(b => b.Reviews)
                .Where(b => b.FreezeStatus == FreezeStatus.None);

            return await ApplyFilters(query, search, sortBy, genreIds).ToListAsync();
        }

        public async Task<Book> GetBookByIdAsync(int id)
        {
            using var db = Db();
            return await db.Books
                .Include(b => b.Author)
                .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
                .Include(b => b.Reviews).ThenInclude(r => r.User)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Book>> GetAuthorBooksAsync(int authorId)
        {
            using var db = Db();
            return await db.Books
                .Include(b => b.Author)
                .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
                .Include(b => b.Reviews)
                .Where(b => b.AuthorId == authorId)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        public async Task<Book> CreateBookAsync(Book book, List<int> genreIds)
        {
            using var db = Db();
            db.Books.Add(book);
            await db.SaveChangesAsync();
            db.BookGenres.AddRange(genreIds.Select(gid => new BookGenre { BookId = book.Id, GenreId = gid }));
            await db.SaveChangesAsync();
            return book;
        }

        public async Task<Book> UpdateBookAsync(Book book, List<int> genreIds)
        {
            using var db = Db();
            var existing = await db.Books.FindAsync(book.Id);
            if (existing == null) return null;
            existing.Title = book.Title;
            existing.Description = book.Description;
            existing.CoverPath = book.CoverPath;
            existing.TextContent = book.TextContent;
            db.BookGenres.RemoveRange(db.BookGenres.Where(bg => bg.BookId == book.Id));
            db.BookGenres.AddRange(genreIds.Select(gid => new BookGenre { BookId = book.Id, GenreId = gid }));
            await db.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> FreezeBookAsync(int bookId, string reason)
        {
            using var db = Db();
            var book = await db.Books.FindAsync(bookId);
            if (book == null) return false;
            book.FreezeStatus = FreezeStatus.Frozen;
            book.FreezeReason = reason;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnfreezeBookAsync(int bookId)
        {
            using var db = Db();
            var book = await db.Books.FindAsync(bookId);
            if (book == null) return false;
            book.FreezeStatus = FreezeStatus.None;
            book.FreezeReason = null;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AppealBookFreezeAsync(int bookId, string text)
        {
            using var db = Db();
            var book = await db.Books.FindAsync(bookId);
            if (book == null || book.FreezeStatus == FreezeStatus.None) return false;
            db.AppealRequests.Add(new AppealRequest { UserId = book.AuthorId, BookId = bookId, AppealText = text, Status = RequestStatus.Pending });
            await db.SaveChangesAsync();
            return true;
        }

        private static IQueryable<Book> ApplyFilters(IQueryable<Book> query, string search, string sortBy, List<int> genreIds)
        {
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(s) || b.Author.FullName.ToLower().Contains(s));
            }
            if (genreIds != null && genreIds.Count > 0)
                query = query.Where(b => b.BookGenres.Any(bg => genreIds.Contains(bg.GenreId)));

            return sortBy == "rating"
                ? query.OrderByDescending(b => b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0)
                : query.OrderBy(b => b.Title);
        }
    }
}
