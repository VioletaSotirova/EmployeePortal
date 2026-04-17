using EmployeePortal.Data.Models;

namespace EmployeePortal.Data.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);
        Task<Notification?> GetByIdAsync(int id);
        Task<IReadOnlyList<Notification>> GetPageForRecipientAsync(string recipientId, int skip, int take, bool? unreadOnly);
        Task<int> CountForRecipientAsync(string recipientId, bool? unreadOnly);
        Task<int> CountUnreadForRecipientAsync(string recipientId);
        void Update(Notification notification);
        Task<int> MarkAllAsReadForRecipientAsync(string recipientId);
        Task SaveChangesAsync();
    }
}
