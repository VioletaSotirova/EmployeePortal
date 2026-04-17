using EmployeePortal.Data.Models;

namespace EmployeePortal.Web.ViewModels.NotificationViewModels
{
    public static class NotificationTypeDisplay
    {
        public static string ToDisplayString(this NotificationType type) =>
            type switch
            {
                NotificationType.LeaveRequestApproved => "Leave request approved",
                NotificationType.LeaveRequestRejected => "Leave request rejected",
                NotificationType.PersonalMessage => "Personal message",
                NotificationType.SalaryPaid => "Salary paid",
                _ => type.ToString()
            };
    }
}
