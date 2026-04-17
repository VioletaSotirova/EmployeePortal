using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class DepartmentBonusPaymentViewModel
    {
        [Required]
        public int DepartmentId { get; set; }

        [Required]
        public int BonusTypeId { get; set; }

        [Required]
        [Range(0.01, 1000000)]
        public decimal Amount { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        [Range(1, 12)]
        public int Month { get; set; }

        [MaxLength(200)]
        public string? ReasonNote { get; set; }

        public IReadOnlyList<DepartmentOptionViewModel> Departments { get; set; } = Array.Empty<DepartmentOptionViewModel>();
        public IReadOnlyList<BonusTypeOptionViewModel> BonusTypes { get; set; } = Array.Empty<BonusTypeOptionViewModel>();
    }
}
