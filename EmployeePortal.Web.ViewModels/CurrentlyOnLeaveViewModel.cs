namespace EmployeePortal.Web.ViewModels
{
    public class CurrentlyOnLeaveViewModel
    {
        public string EmployeeName { get; set; } = null!;
        public string LeaveTypeName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
