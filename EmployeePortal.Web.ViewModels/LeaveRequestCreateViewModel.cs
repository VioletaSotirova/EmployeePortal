using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Web.ViewModels
{
    public class LeaveRequestCreateViewModel
    {
        [Required]
        public int SelectedLeaveTypeId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public List<LeaveTypeDropdownViewModel> LeaveTypes { get; set; } = new();

    }
}
