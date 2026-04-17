namespace EmployeePortal.Web.ViewModels
{
    public class AdminUserRoleRowViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool IsHr { get; set; }
    }
}
