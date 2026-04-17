using EmployeePortal.Data.Models;
using EmployeePortal.Web.ViewModels.NotificationViewModels;

namespace EmployeePortal.Services.Data.Interfaces
{
    public interface INotificationService
    {
        Task<int> GetUnreadCountAsync(string userId);
        Task<NotificationInboxPageViewModel> GetInboxPageAsync(string userId, int page, int pageSize, bool? unreadOnly);
        Task<NotificationListItemViewModel?> GetByIdForUserAsync(int notificationId, string userId, bool markAsReadIfUnread = false);
        Task CreateAsync(string recipientId, string title, string message, NotificationType type, string? senderId = null);
        Task MarkAsReadAsync(int notificationId, string userId);
        Task MarkAllAsReadAsync(string userId);

    }
}
