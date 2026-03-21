namespace EmployeePortal.Web.ViewModels
{
    public class LeaveRequestDetailsViewModel
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string LeaveTypeName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
        public string? HrComment { get; set; }
    }
}
