using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePortal.Web.ViewModels
{
    public class LeaveRequestHrListItemViewModel
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string LeaveTypeName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
