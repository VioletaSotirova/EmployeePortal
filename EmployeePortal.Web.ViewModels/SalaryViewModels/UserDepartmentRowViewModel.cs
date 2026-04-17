namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class UserDepartmentRowViewModel
    {
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int? DepartmentId { get; set; }
        public bool IsActive { get; set; }
    }
}
