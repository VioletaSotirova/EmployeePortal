namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class EmployeeSalarySetupRowViewModel
    {
        public string UserId { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; } = "No department";
        public decimal BaseSalary { get; set; }
        public bool IsPaid { get; set; }
    }
}
