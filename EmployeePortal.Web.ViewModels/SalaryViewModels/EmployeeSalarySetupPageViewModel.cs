namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class EmployeeSalarySetupPageViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int? DepartmentId { get; set; }
        public IReadOnlyList<DepartmentOptionViewModel> Departments { get; set; } = Array.Empty<DepartmentOptionViewModel>();
        public IReadOnlyList<EmployeeSalarySetupRowViewModel> Employees { get; set; } = Array.Empty<EmployeeSalarySetupRowViewModel>();
    }
}
