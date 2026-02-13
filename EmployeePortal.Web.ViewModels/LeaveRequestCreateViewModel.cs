using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Web.ViewModels
{
    public class LeaveRequestCreateViewModel
    {
        [Required]
        public string LeaveTypeName { get; set; } = null!;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

    }
}
