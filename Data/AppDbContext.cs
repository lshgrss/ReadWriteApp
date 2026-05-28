using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Models;

namespace ReadWriteApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<BookGenre> BookGenres { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<UserBook> UserBooks { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<AuthorRequest> AuthorRequests { get; set; }
        public DbSet<AppealRequest> AppealRequests { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Составной ключ для связующих таблиц
            modelBuilder.Entity<BookGenre>()
                .HasKey(bg => new { bg.BookId, bg.GenreId });

            modelBuilder.Entity<UserBook>()
                .HasKey(ub => new { ub.UserId, ub.BookId });

            // Связи BookGenre
            modelBuilder.Entity<BookGenre>()
                .HasOne(bg => bg.Book)
                .WithMany(b => b.BookGenres)
                .HasForeignKey(bg => bg.BookId);

            modelBuilder.Entity<BookGenre>()
                .HasOne(bg => bg.Genre)
                .WithMany(g => g.BookGenres)
                .HasForeignKey(bg => bg.GenreId);

            // Связи UserBook
            modelBuilder.Entity<UserBook>()
                .HasOne(ub => ub.User)
                .WithMany(u => u.UserBooks)
                .HasForeignKey(ub => ub.UserId);

            modelBuilder.Entity<UserBook>()
                .HasOne(ub => ub.Book)
                .WithMany(b => b.UserBooks)
                .HasForeignKey(ub => ub.BookId);

            // Book → Author (без каскадного удаления, чтобы не удалять книги при удалении автора)
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(u => u.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint — несколько опциональных FK, отключаем каскад
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Reporter)
                .WithMany(u => u.Complaints)
                .HasForeignKey(c => c.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.TargetUser)
                .WithMany()
                .HasForeignKey(c => c.TargetUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Book)
                .WithMany(b => b.Complaints)
                .HasForeignKey(c => c.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Review)
                .WithMany(r => r.Complaints)
                .HasForeignKey(c => c.ReviewId)
                .OnDelete(DeleteBehavior.Restrict);

            // AppealRequest — опциональная FK на Book
            modelBuilder.Entity<AppealRequest>()
                .HasOne(a => a.Book)
                .WithMany()
                .HasForeignKey(a => a.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed данных — жанры
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Фантастика" },
                new Genre { Id = 2, Name = "Фэнтези" },
                new Genre { Id = 3, Name = "Роман" },
                new Genre { Id = 4, Name = "Детектив" },
                new Genre { Id = 5, Name = "Приключения" },
                new Genre { Id = 6, Name = "Ужасы" },
                new Genre { Id = 7, Name = "Поэзия" },
                new Genre { Id = 8, Name = "Научная литература" }
            );
        }
    }
}
