using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services
{
    public class ComplaintService : IComplaintService
    {
        private readonly IServiceProvider _sp;
        public ComplaintService(IServiceProvider sp) => _sp = sp;
        private AppDbContext Db() => _sp.GetRequiredService<AppDbContext>();

        public async Task<bool> FileComplaintAsync(int reporterId, string reason,
            int? bookId = null, int? reviewId = null, int? targetUserId = null)
        {
            using var db = Db();
            db.Complaints.Add(new Complaint
            {
                ReporterId   = reporterId, Reason = reason,
                BookId       = bookId,    ReviewId = reviewId,
                TargetUserId = targetUserId,
                Status       = RequestStatus.Pending
            });
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<List<Complaint>> GetPendingComplaintsAsync()
        {
            using var db = Db();
            return await db.Complaints
                .Include(c => c.Reporter)
                .Include(c => c.Book)
                .Include(c => c.Review)
                .Include(c => c.TargetUser)
                .Where(c => c.Status == RequestStatus.Pending)
                .ToListAsync();
        }

        public async Task<bool> ResolveComplaintAsync(int complaintId, bool approve)
        {
            using var db = Db();
            var c = await db.Complaints.FindAsync(complaintId);
            if (c == null) return false;
            c.Status = approve ? RequestStatus.Approved : RequestStatus.Rejected;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<List<AuthorRequest>> GetPendingAuthorRequestsAsync()
        {
            using var db = Db();
            return await db.AuthorRequests
                .Include(r => r.User)
                .Where(r => r.Status == RequestStatus.Pending)
                .ToListAsync();
        }

        public async Task<bool> ResolveAuthorRequestAsync(int requestId, bool approve)
        {
            using var db = Db();
            var r = await db.AuthorRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == requestId);
            if (r == null) return false;
            r.Status = approve ? RequestStatus.Approved : RequestStatus.Rejected;
            if (approve && r.User.Role == UserRole.Reader)
                r.User.Role = UserRole.Author;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<List<AppealRequest>> GetPendingAppealsAsync()
        {
            using var db = Db();
            return await db.AppealRequests
                .Include(a => a.User)
                .Include(a => a.Book)
                .Where(a => a.Status == RequestStatus.Pending)
                .ToListAsync();
        }

        public async Task<bool> ResolveAppealAsync(int appealId, bool approve)
        {
            using var db = Db();
            var a = await db.AppealRequests
                .Include(a => a.User)
                .Include(a => a.Book)
                .FirstOrDefaultAsync(a => a.Id == appealId);
            if (a == null) return false;
            a.Status = approve ? RequestStatus.Approved : RequestStatus.Rejected;
            if (approve)
            {
                if (a.BookId.HasValue && a.Book != null)
                {
                    a.Book.FreezeStatus = FreezeStatus.None;
                    a.Book.FreezeReason = null;
                }
                else
                {
                    a.User.FreezeStatus = FreezeStatus.None;
                    a.User.FreezeReason = null;
                }
            }
            await db.SaveChangesAsync();
            return true;
        }
    }
}
