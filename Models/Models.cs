using System;
using System.Collections.Generic;

namespace ReadWriteApp.Models
{
    public enum UserRole
    {
        Reader = 0,
        Author = 1,
        Admin  = 2
    }

    public enum FreezeStatus
    {
        None   = 0,
        Frozen = 1
    }

    public enum BookListStatus
    {
        Abandoned = 0,
        Planned   = 1,
        Reading   = 2,
        Finished  = 3
    }

    public enum RequestStatus
    {
        Pending  = 0,
        Approved = 1,
        Rejected = 2
    }

    public class User
    {
        public int         Id           { get; set; }
        public string      Login        { get; set; } = "";
        public string      PasswordHash { get; set; } = "";
        public string      FullName     { get; set; } = "";
        public string      Email        { get; set; } = "";
        public UserRole    Role         { get; set; } = UserRole.Reader;
        public FreezeStatus FreezeStatus { get; set; } = FreezeStatus.None;
        public string?     FreezeReason { get; set; }   // nullable

        public ICollection<Book>          Books          { get; set; } = new List<Book>();
        public ICollection<Review>        Reviews        { get; set; } = new List<Review>();
        public ICollection<UserBook>      UserBooks      { get; set; } = new List<UserBook>();
        public ICollection<Complaint>     Complaints     { get; set; } = new List<Complaint>();
        public ICollection<AuthorRequest> AuthorRequests { get; set; } = new List<AuthorRequest>();
        public ICollection<AppealRequest> AppealRequests { get; set; } = new List<AppealRequest>();
    }

    public class Genre
    {
        public int    Id   { get; set; }
        public string Name { get; set; } = "";
        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }

    public class Book
    {
        public int          Id           { get; set; }
        public string       Title        { get; set; } = "";
        public string       Description  { get; set; } = "";
        public string?      CoverPath    { get; set; }   // nullable
        public string       TextContent  { get; set; } = "";
        public int          AuthorId     { get; set; }
        public User         Author       { get; set; } = null!;
        public FreezeStatus FreezeStatus { get; set; } = FreezeStatus.None;
        public string?      FreezeReason { get; set; }   // nullable
        public DateTime     CreatedAt    { get; set; } = DateTime.UtcNow;

        public ICollection<BookGenre>  BookGenres { get; set; } = new List<BookGenre>();
        public ICollection<Review>     Reviews    { get; set; } = new List<Review>();
        public ICollection<UserBook>   UserBooks  { get; set; } = new List<UserBook>();
        public ICollection<Complaint>  Complaints { get; set; } = new List<Complaint>();
    }

    public class BookGenre
    {
        public int   BookId  { get; set; }
        public Book  Book    { get; set; } = null!;
        public int   GenreId { get; set; }
        public Genre Genre   { get; set; } = null!;
    }

    public class Review
    {
        public int          Id           { get; set; }
        public int          BookId       { get; set; }
        public Book         Book         { get; set; } = null!;
        public int          UserId       { get; set; }
        public User         User         { get; set; } = null!;
        public int          Rating       { get; set; }
        public string       Text         { get; set; } = "";
        public DateTime     CreatedAt    { get; set; } = DateTime.UtcNow;
        public FreezeStatus FreezeStatus { get; set; } = FreezeStatus.None;
        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    }

    public class UserBook
    {
        public int            UserId { get; set; }
        public User           User   { get; set; } = null!;
        public int            BookId { get; set; }
        public Book           Book   { get; set; } = null!;
        public BookListStatus Status { get; set; }
    }

    public class Complaint
    {
        public int            Id           { get; set; }
        public int            ReporterId   { get; set; }
        public User           Reporter     { get; set; } = null!;
        public string         Reason       { get; set; } = "";
        public RequestStatus  Status       { get; set; } = RequestStatus.Pending;
        public DateTime       CreatedAt    { get; set; } = DateTime.UtcNow;

        public int?    BookId       { get; set; }
        public Book?   Book         { get; set; }
        public int?    ReviewId     { get; set; }
        public Review? Review       { get; set; }
        public int?    TargetUserId { get; set; }
        public User?   TargetUser   { get; set; }
    }

    public class AuthorRequest
    {
        public int           Id        { get; set; }
        public int           UserId    { get; set; }
        public User          User      { get; set; } = null!;
        public RequestStatus Status    { get; set; } = RequestStatus.Pending;
        public DateTime      CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class AppealRequest
    {
        public int           Id         { get; set; }
        public int           UserId     { get; set; }
        public User          User       { get; set; } = null!;
        public string        AppealText { get; set; } = "";
        public RequestStatus Status     { get; set; } = RequestStatus.Pending;
        public DateTime      CreatedAt  { get; set; } = DateTime.UtcNow;

        public int?   BookId { get; set; }
        public Book?  Book   { get; set; }
    }
}
