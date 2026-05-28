using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp
{
    public static class TestData
    {
        public static void Initialize(AppDbContext db)
        {
            if (db.Users.Any()) return;

            var admin = new User { Login = "admin", PasswordHash = Hash("admin123"), FullName = "Администратор Системы", Email = "admin@readwrite.ru", Role = UserRole.Admin };
            var author = new User { Login = "author1", PasswordHash = Hash("author123"), FullName = "Александр Иванов", Email = "author1@readwrite.ru", Role = UserRole.Author };
            var author2 = new User { Login = "author2", PasswordHash = Hash("author123"), FullName = "Мария Петрова", Email = "author2@readwrite.ru", Role = UserRole.Author };
            var reader = new User { Login = "reader1", PasswordHash = Hash("reader123"), FullName = "Иван Читателев", Email = "reader1@readwrite.ru", Role = UserRole.Reader };

            db.Users.AddRange(admin, author, author2, reader);
            db.SaveChanges();

            var book1 = new Book { Title = "Звёздный путь", Description = "История о путешествии через галактику.", TextContent = "Глава 1. Когда корабль оторвался от Земли...", AuthorId = author.Id };
            var book2 = new Book { Title = "Тени прошлого", Description = "Детектив о преступлении столетней давности.", TextContent = "Глава 1. Дождь барабанил по крыше особняка...", AuthorId = author.Id };
            var book3 = new Book { Title = "Лесная сказка", Description = "Волшебная история для тех, кто верит в чудеса.", TextContent = "В одном далёком лесу жил маленький гном...", AuthorId = author2.Id };
            var book4 = new Book { Title = "Код Вселенной", Description = "Научно-популярная книга о квантовой физике.", TextContent = "Введение. Вселенная полна загадок...", AuthorId = author2.Id };

            db.Books.AddRange(book1, book2, book3, book4);
            db.SaveChanges();

            db.BookGenres.AddRange(
                new BookGenre { BookId = book1.Id, GenreId = 1 },
                new BookGenre { BookId = book1.Id, GenreId = 5 },
                new BookGenre { BookId = book2.Id, GenreId = 4 },
                new BookGenre { BookId = book3.Id, GenreId = 2 },
                new BookGenre { BookId = book4.Id, GenreId = 8 });

            db.Reviews.AddRange(
                new Review { BookId = book1.Id, UserId = reader.Id, Rating = 5, Text = "Отличная книга!" },
                new Review { BookId = book2.Id, UserId = reader.Id, Rating = 5, Text = "Лучший детектив!" },
                new Review { BookId = book3.Id, UserId = reader.Id, Rating = 4, Text = "Добрая история." });

            db.UserBooks.AddRange(
                new UserBook { UserId = reader.Id, BookId = book1.Id, Status = BookListStatus.Reading },
                new UserBook { UserId = reader.Id, BookId = book2.Id, Status = BookListStatus.Finished },
                new UserBook { UserId = reader.Id, BookId = book3.Id, Status = BookListStatus.Planned });

            db.Complaints.Add(new Complaint { ReporterId = reader.Id, BookId = book2.Id, Reason = "Подозрительный контент", Status = RequestStatus.Pending });
            db.AuthorRequests.Add(new AuthorRequest { UserId = reader.Id, Status = RequestStatus.Pending });
            db.SaveChanges();
        }

        private static string Hash(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }
    }
}
