using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class BonusTypeCreateViewModel
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
    }
}
