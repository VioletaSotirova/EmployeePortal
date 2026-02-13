using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeePortal.Data.Models
{
    public class LeaveRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EmployeeId { get; set; } = null!;

        [ForeignKey(nameof(EmployeeId))]
        public ApplicationUser Employee { get; set; } = null!;

        [Required]
        public int LeaveTypeId { get; set; }

        public LeaveType LeaveType { get; set; } = null!;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public int TotalDays { get; set; }

        [Required]
        public LeaveRequestStatus Status { get; set; }

        public string? ReviewedByHrId { get; set; }
        public ApplicationUser? ReviewedByHr { get; set; }

        [MaxLength(500)]
        public string? HrComment { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }

    public enum LeaveRequestStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Cancelled = 3
    }
}
