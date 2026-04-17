using EmployeePortal.Data.Models;
using EmployeePortal.Data.Repositories.Interfaces;
using EmployeePortal.Services.Data.Interfaces;
using EmployeePortal.Web.ViewModels.NotificationViewModels;

namespace EmployeePortal.Services.Data
{
    public class NotificationService : INotificationService
    {
        private const int MaxPageSize = 100;

        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task CreateAsync(string recipientId, string title, string message, NotificationType type, string? senderId = null)
        {
            if (string.IsNullOrWhiteSpace(recipientId))
            {
                throw new ArgumentException("Recipient id cannot be empty.", nameof(recipientId));
            }

            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(message);

            var trimmedTitle = title.Trim();
            var trimmedMessage = message.Trim();

            if (trimmedTitle.Length == 0)
            {
                throw new ArgumentException("Title cannot be empty.", nameof(title));
            }

            if (trimmedMessage.Length == 0)
            {
                throw new ArgumentException("Message cannot be empty.", nameof(message));
            }

            if (trimmedTitle.Length > 200)
            {
                throw new ArgumentException("Title cannot exceed 200 characters.", nameof(title));
            }

            if (trimmedMessage.Length > 500)
            {
                throw new ArgumentException("Message cannot exceed 500 characters.", nameof(message));
            }

            var notification = new Notification
            {
                RecipientId = recipientId,
                SenderId = string.IsNullOrWhiteSpace(senderId) ? null : senderId,
                Title = trimmedTitle,
                Message = trimmedMessage,
                Type = type,
                IsRead = false,
                CreatedOn = DateTime.UtcNow
            };

            await _notificationRepository.AddAsync(notification);
            await _notificationRepository.SaveChangesAsync();
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User id cannot be empty.", nameof(userId));
            }

            return await _notificationRepository.CountUnreadForRecipientAsync(userId);
        }

        public async Task<NotificationInboxPageViewModel> GetInboxPageAsync(
            string userId,
            int page,
            int pageSize,
            bool? unreadOnly)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User id cannot be empty.", nameof(userId));
            }

            if (page < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(page), "Page must be at least 1.");
            }

            if (pageSize < 1 || pageSize > MaxPageSize)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize), $"Page size must be between 1 and {MaxPageSize}.");
            }

            var skip = (page - 1) * pageSize;

            var total = await _notificationRepository.CountForRecipientAsync(userId, unreadOnly);
            var rows = await _notificationRepository.GetPageForRecipientAsync(userId, skip, pageSize, unreadOnly);

            var items = rows.Select(n => new NotificationListItemViewModel
            {
                Id = n.Id,
                Type = n.Type,
                Title = n.Title,
                Message = n.Message,
                CreatedOn = n.CreatedOn,
                IsRead = n.IsRead,
                SenderDisplayName = FormatSenderDisplayName(n.Sender)
            }).ToList();

            return new NotificationInboxPageViewModel
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<NotificationListItemViewModel?> GetByIdForUserAsync(
            int notificationId,
            string userId,
            bool markAsReadIfUnread = false)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User id cannot be empty.", nameof(userId));
            }

            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification == null || notification.RecipientId != userId)
            {
                return null;
            }

            if (markAsReadIfUnread && !notification.IsRead)
            {
                notification.IsRead = true;
                _notificationRepository.Update(notification);
                await _notificationRepository.SaveChangesAsync();
            }

            return MapToListItem(notification);
        }

        private static NotificationListItemViewModel MapToListItem(Notification notification)
        {
            return new NotificationListItemViewModel
            {
                Id = notification.Id,
                Type = notification.Type,
                Title = notification.Title,
                Message = notification.Message,
                CreatedOn = notification.CreatedOn,
                IsRead = notification.IsRead,
                SenderDisplayName = FormatSenderDisplayName(notification.Sender)
            };
        }

        private static string? FormatSenderDisplayName(ApplicationUser? sender)
        {
            if (sender == null)
            {
                return null;
            }

            var name = $"{sender.FirstName} {sender.LastName}".Trim();
            return string.IsNullOrEmpty(name) ? sender.Email : name;
        }

        public async Task MarkAsReadAsync(int notificationId, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User id cannot be empty.", nameof(userId));
            }

            var notification = await _notificationRepository.GetByIdAsync(notificationId);

            if (notification == null)
            {
                throw new InvalidOperationException("Notification not found.");
            }

            if (notification.RecipientId != userId)
            {
                throw new InvalidOperationException("You cannot modify this notification.");
            }

            if (notification.IsRead)
            {
                return;
            }

            notification.IsRead = true;
            _notificationRepository.Update(notification);
            await _notificationRepository.SaveChangesAsync();
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentException("User id cannot be empty.", nameof(userId));
            }

            await _notificationRepository.MarkAllAsReadForRecipientAsync(userId);
        }
    }
}
