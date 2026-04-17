using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Data.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ApplicationDbContext _context;
        public NotificationRepository(ApplicationDbContext context)
        {
            this._context = context;
        }
        public async Task AddAsync(Notification notification)
        {
            await _context.Notifications.AddAsync(notification);
        }
        public async Task<int> CountForRecipientAsync(string recipientId, bool? unreadOnly)
        {
            IQueryable<Notification> query = _context.Notifications
                .Where(n => n.RecipientId == recipientId);

            if (unreadOnly == true)
            {
                query = query.Where(n => !n.IsRead);
            }
            else if (unreadOnly == false)
            {
                query = query.Where(n => n.IsRead);
            }

            return await query.CountAsync();
        }
        public async Task<int> CountUnreadForRecipientAsync(string recipientId)
        {
            return await CountForRecipientAsync(recipientId, unreadOnly: true);
        }
        public async Task<Notification?> GetByIdAsync(int id)
        {
            return await _context.Notifications
                .Include(n => n.Sender)
                .FirstOrDefaultAsync(n => n.Id == id);
        }
        public async Task<IReadOnlyList<Notification>> GetPageForRecipientAsync(string recipientId, int skip, int take, bool? unreadOnly)
        {
            IQueryable<Notification> query = _context.Notifications
                .AsNoTracking()
                .Where(n => n.RecipientId == recipientId);

            if (unreadOnly == true)
            {
                query = query.Where(n => !n.IsRead);
            }
            else if (unreadOnly == false)
            {
                query = query.Where(n => n.IsRead);
            }
            return await query
                .Include(n => n.Sender)
                .OrderByDescending(n => n.CreatedOn)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }
        public async Task<int> MarkAllAsReadForRecipientAsync(string recipientId)
        {
            return await _context.Notifications
                .Where(n => n.RecipientId == recipientId && !n.IsRead)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(n => n.IsRead, true));
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public void Update(Notification notification)
        {
            _context.Update(notification);
        }
    }
}
