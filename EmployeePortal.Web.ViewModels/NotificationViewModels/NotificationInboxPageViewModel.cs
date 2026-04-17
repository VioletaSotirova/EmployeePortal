namespace EmployeePortal.Web.ViewModels.NotificationViewModels
{
    public class NotificationInboxPageViewModel
    {
        public IReadOnlyList<NotificationListItemViewModel> Items { get; set; } = Array.Empty<NotificationListItemViewModel>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
