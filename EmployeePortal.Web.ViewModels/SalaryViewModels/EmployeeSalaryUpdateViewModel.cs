using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class EmployeeSalaryUpdateViewModel
    {
        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public int Year { get; set; }

        [Required]
        [Range(1, 12)]
        public int Month { get; set; }

        public int? DepartmentId { get; set; }

        [Range(0, 1000000)]
        public decimal BaseSalary { get; set; }
    }
}
