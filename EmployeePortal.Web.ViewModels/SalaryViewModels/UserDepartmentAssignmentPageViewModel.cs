namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class UserDepartmentAssignmentPageViewModel
    {
        public IReadOnlyList<DepartmentOptionViewModel> Departments { get; set; } = Array.Empty<DepartmentOptionViewModel>();
        public IReadOnlyList<UserDepartmentRowViewModel> Users { get; set; } = Array.Empty<UserDepartmentRowViewModel>();
    }
}
