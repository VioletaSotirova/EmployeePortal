namespace EmployeePortal.Web.ViewModels
{
    public class LeaveRequestAdminFilterViewModel
    {
        public string? EmployeeName { get; set; }
        public int? LeaveTypeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Status { get; set; } 
    }
}
