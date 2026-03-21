namespace EmployeePortal.Web.ViewModels.DashboardViewModels
{
    public class HrDashboardViewModel
    {
        public int PendingCount { get; set; }
        public int OnLeaveTodayCount { get; set; } 
        public int UnreadNotificationsCount { get; set; } 
        public List<LeaveRequestViewModel> LatestPending { get; set; } = new();
    }
}
