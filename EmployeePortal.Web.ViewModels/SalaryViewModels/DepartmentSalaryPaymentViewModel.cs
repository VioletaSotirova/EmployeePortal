using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class DepartmentSalaryPaymentViewModel
    {
        [Required]
        public int DepartmentId { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        [Range(1, 12)]
        public int Month { get; set; }

        public IReadOnlyList<DepartmentOptionViewModel> Departments { get; set; } = Array.Empty<DepartmentOptionViewModel>();
    }
}
