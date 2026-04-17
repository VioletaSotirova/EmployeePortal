using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Web.ViewModels.SalaryViewModels
{
    public class UserDepartmentUpdateViewModel
    {
        [Required]
        public string UserId { get; set; } = null!;

        public int? DepartmentId { get; set; }
    }
}
