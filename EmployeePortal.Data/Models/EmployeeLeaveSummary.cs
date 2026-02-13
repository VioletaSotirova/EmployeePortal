using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EmployeePortal.Data.Models
{
    public class EmployeeLeaveSummary
    {
        [Key]
        public int Id { get; set; }

        public int LeaveTypeId { get; set; }

        [ForeignKey(nameof(LeaveTypeId))]
        public LeaveType LeaveType { get; set; } = null!;

        public string ApplicationUserId { get; set; }

        [ForeignKey(nameof(ApplicationUserId))]
        public ApplicationUser ApplicationUser { get; set; } = null!;

        public int Year { get; set; }

        [Required]
        public int TotalDays { get; set; }

        [Required]
        public int UsedDays { get; set; } = 0;

    }
}
