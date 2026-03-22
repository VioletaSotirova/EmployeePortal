using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EmployeePortal.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = null!;

        [Required]
        public DateTime HireDate { get; set; }
        public DateTime? LeaveDate { get; set; }
        public bool IsActive => LeaveDate == null;
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new HashSet<LeaveRequest>();
        public ICollection<LeaveRequest> LeaveRequestsReviewed { get; set; } = new List<LeaveRequest>();
        public ICollection<Salary> Salaries { get; set; } = new HashSet<Salary>();
        public ICollection<Notification> Notifications { get; set; } = new HashSet<Notification>();
        public ICollection<EmployeeLeaveSummary> LeaveSummaries { get; set; } = new List<EmployeeLeaveSummary>();
    }
}
