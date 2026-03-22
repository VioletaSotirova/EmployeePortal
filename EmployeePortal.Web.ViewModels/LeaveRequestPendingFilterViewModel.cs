using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeePortal.Web.ViewModels
{
    public class LeaveRequestPendingFilterViewModel
    {
        public string? EmployeeName { get; set; }
        public int? LeaveTypeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
