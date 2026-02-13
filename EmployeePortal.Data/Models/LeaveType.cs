using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Data.Models
{
    public class LeaveType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        [Required]
        public int DefaultDaysPerYear { get; set; }

        [Required]
        public bool CountsTowardAnnualLeave { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new HashSet<LeaveRequest>();
        public ICollection<EmployeeLeaveSummary> LeaveSummaries { get; set; } = new List<EmployeeLeaveSummary>();
    }
}
