using System.Collections.Generic;
using System.Threading.Tasks;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public interface IReviewService
    {
        Task<List<Review>> GetBookReviewsAsync(int bookId);
        Task<List<Review>> GetUserReviewsAsync(int userId);
        Task<Review> AddReviewAsync(int bookId, int userId, int rating, string text);
        Task<bool> FreezeReviewAsync(int reviewId, string reason);
        Task<bool> ComplainReviewAsync(int reviewId, int reporterId, string reason);
    }
}
