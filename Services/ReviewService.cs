using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IServiceProvider _sp;
        public ReviewService(IServiceProvider sp) => _sp = sp;
        private AppDbContext Db() => _sp.GetRequiredService<AppDbContext>();

        public async Task<List<Review>> GetBookReviewsAsync(int bookId)
        {
            using var db = Db();
            return await db.Reviews
                .Include(r => r.User)
                .Where(r => r.BookId == bookId &&
                            r.FreezeStatus == FreezeStatus.None)
                .ToListAsync();
        }

        public async Task<List<Review>> GetUserReviewsAsync(int userId)
        {
            using var db = Db();
            return await db.Reviews
                .Include(r => r.Book)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<Review> AddReviewAsync(int bookId, int userId,
                                                   int rating, string text)
        {
            using var db = Db();
            var review = new Review
            {
                BookId = bookId, UserId = userId,
                Rating = rating, Text   = text
            };
            db.Reviews.Add(review);
            await db.SaveChangesAsync();
            return review;
        }

        public async Task<bool> FreezeReviewAsync(int reviewId, string reason)
        {
            using var db = Db();
            var review = await db.Reviews.FindAsync(reviewId);
            if (review == null) return false;
            review.FreezeStatus = FreezeStatus.Frozen;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ComplainReviewAsync(int reviewId,
                                                     int reporterId, string reason)
        {
            using var db = Db();
            db.Complaints.Add(new Complaint
            {
                ReviewId   = reviewId,
                ReporterId = reporterId,
                Reason     = reason,
                Status     = RequestStatus.Pending
            });
            await db.SaveChangesAsync();
            return true;
        }
    }
}
