using System.Collections.Generic;
using System.Threading.Tasks;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public interface IComplaintService
    {
        Task<bool> FileComplaintAsync(int reporterId, string reason,
                                      int? bookId = null, int? reviewId = null, int? targetUserId = null);
        Task<List<Complaint>> GetPendingComplaintsAsync();
        Task<bool> ResolveComplaintAsync(int complaintId, bool approve);

        Task<List<AuthorRequest>> GetPendingAuthorRequestsAsync();
        Task<bool> ResolveAuthorRequestAsync(int requestId, bool approve);

        Task<List<AppealRequest>> GetPendingAppealsAsync();
        Task<bool> ResolveAppealAsync(int appealId, bool approve);
    }
}
