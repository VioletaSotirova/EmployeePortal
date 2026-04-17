using EmployeePortal.Data.Models;

namespace EmployeePortal.Web.ViewModels.NotificationViewModels
{
    public class NotificationListItemViewModel
    {
        public int Id { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
        public bool IsRead { get; set; }

        public string? SenderDisplayName { get; set; }
    }
}
